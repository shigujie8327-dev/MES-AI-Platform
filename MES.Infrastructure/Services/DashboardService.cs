using MES.Application.DTOs;
using MES.Application.Interfaces;
using MES.Application.Models.Calculations;
using Microsoft.EntityFrameworkCore;

namespace MES.Infrastructure.Services;

public sealed class DashboardService(
    AppDbContext dbContext,
    IOeeCalculationService oeeCalculationService) : IDashboardService
{
    public async Task<DashboardFiltersDto> GetFiltersAsync(
        CancellationToken cancellationToken = default)
    {
        var lines = await dbContext.ProductionLines.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Code)
            .Select(x => new DashboardLineOptionDto(x.Id, x.Code, x.Name))
            .ToListAsync(cancellationToken);

        var shifts = await dbContext.ShiftCalendars.AsNoTracking()
            .Where(x => x.Shift.IsActive)
            .OrderByDescending(x => x.WorkDate)
            .ThenBy(x => x.StartDateTime)
            .Select(x => new DashboardShiftOptionDto(
                x.Id,
                x.ShiftId,
                x.Shift.Code,
                x.Shift.Name,
                x.WorkDate,
                x.StartDateTime,
                x.EndDateTime))
            .ToListAsync(cancellationToken);

        var defaultRun = await dbContext.ProductionRuns.AsNoTracking()
            .OrderBy(x => x.Status == "Running" ? 0 : 1)
            .ThenByDescending(x => x.StartTime)
            .Select(x => new { x.ProductionLineId, x.ShiftCalendarId })
            .FirstOrDefaultAsync(cancellationToken);

        return new DashboardFiltersDto(
            lines,
            shifts,
            defaultRun?.ProductionLineId ?? lines.FirstOrDefault()?.Id,
            defaultRun?.ShiftCalendarId ?? shifts.FirstOrDefault()?.ShiftCalendarId);
    }

    public async Task<LineOverviewDto?> GetLineOverviewAsync(
        Guid? lineId = null,
        Guid? shiftCalendarId = null,
        CancellationToken cancellationToken = default)
    {
        var run = await dbContext.ProductionRuns
            .AsNoTracking()
            .Include(x => x.ProductionLine)
            .Include(x => x.ProductionOrder)
                .ThenInclude(x => x.Material)
            .Include(x => x.ShiftCalendar)
                .ThenInclude(x => x.Shift)
            .Where(x => (!lineId.HasValue || x.ProductionLineId == lineId.Value)
                && (!shiftCalendarId.HasValue || x.ShiftCalendarId == shiftCalendarId.Value))
            .OrderBy(x => x.Status == "Running" ? 0 : 1)
            .ThenByDescending(x => x.StartTime)
            .FirstOrDefaultAsync(cancellationToken);

        if (run is null)
        {
            return null;
        }

        var oeeRecord = await dbContext.OeeRecords.AsNoTracking()
            .Where(x => x.ProductionRunId == run.Id)
            .OrderByDescending(x => x.RecordTime)
            .FirstOrDefaultAsync(cancellationToken);

        var lineStatus = await dbContext.LineStatusSnapshots.AsNoTracking()
            .Where(x => x.ProductionLineId == run.ProductionLineId
                && x.ShiftCalendarId == run.ShiftCalendarId)
            .OrderByDescending(x => x.SnapshotTime)
            .FirstOrDefaultAsync(cancellationToken);

        var kpi = await dbContext.KpiSummaries.AsNoTracking()
            .Where(x => x.ProductionLineId == run.ProductionLineId
                && x.ShiftCalendarId == run.ShiftCalendarId)
            .OrderByDescending(x => x.SnapshotTime)
            .FirstOrDefaultAsync(cancellationToken);

        var hourlyRecords = await dbContext.HourlyProductions.AsNoTracking()
            .Where(x => x.ProductionRunId == run.Id)
            .OrderBy(x => x.PeriodStart)
            .ToListAsync(cancellationToken);
        var hourly = hourlyRecords.Select(x => new HourlyProductionDto(
            x.PeriodStart,
            x.PeriodEnd,
            x.PeriodStart.ToString("HH:mm"),
            x.TargetQty,
            x.ActualQty,
            x.GoodQty,
            x.ScrapQty)).ToList();

        var downtimeRecords = await dbContext.DowntimeEvents.AsNoTracking()
            .Where(x => x.ProductionRunId == run.Id)
            .Include(x => x.Machine)
            .Include(x => x.DowntimeReason)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);
        var downtime = downtimeRecords.Select(x => new DowntimeGanttDto(
                x.Id,
                x.Machine != null ? x.Machine.Code : null,
                x.DowntimeReason != null ? x.DowntimeReason.Code : null,
                x.DowntimeReason != null ? x.DowntimeReason.Name : null,
                x.StartTime,
                x.EndTime,
                x.StartTime.ToString("HH:mm"),
                x.EndTime?.ToString("HH:mm"),
                x.DurationMinutes,
                x.IsPlanned ? "Planned" : "Unplanned",
                x.IsPlanned,
                x.Comment)).ToList();

        var oee = CreateOeeDto(oeeRecord);
        var status = lineStatus is null
            ? new LineStatusDto(DateTime.UtcNow, "Unknown", 0, 0, 0, 0, 0, 0, 0, 0)
            : new LineStatusDto(
                lineStatus.SnapshotTime,
                lineStatus.Status,
                lineStatus.StatusDurationMinutes,
                lineStatus.CycleTimeTargetSeconds,
                lineStatus.CycleTimeActualSeconds,
                lineStatus.ManPowerTarget,
                lineStatus.ManPowerActual,
                lineStatus.IssuesCount,
                lineStatus.ExceptionsCount,
                lineStatus.MaintenanceRequestCount);
        var kpiDto = kpi is null
            ? new LineKpiDto(DateTime.UtcNow, 0, 0, 0, 0, 0, 0)
            : new LineKpiDto(
                kpi.SnapshotTime,
                kpi.Productivity,
                kpi.Fttq,
                kpi.LastShiftQty,
                kpi.AvgLotSizeWeek,
                kpi.LastChangeoverMinutes,
                kpi.AvgChangeoverMinutesWeek);

        return new LineOverviewDto(
            run.ProductionLineId,
            run.ShiftCalendarId,
            run.Id,
            run.ProductionLine.Code,
            run.ProductionLine.Name,
            run.ShiftCalendar.Shift.Name,
            run.ShiftCalendar.WorkDate,
            run.ProductionOrder.Material.Code,
            run.ProductionOrder.Material.Description ?? run.ProductionOrder.Material.Name,
            run.ProductionVersion,
            run.StartTime,
            run.EndTime,
            oee,
            status,
            kpiDto,
            hourly,
            downtime);
    }

    private OeeOverviewDto CreateOeeDto(MES.Domain.OEE.OeeRecord? record)
    {
        if (record is null)
        {
            return new(
                DateTime.UtcNow, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                KpiHealthStatus.Unknown,
                KpiHealthStatus.Unknown,
                KpiHealthStatus.Unknown,
                KpiHealthStatus.Unknown);
        }

        var result = oeeCalculationService.Calculate(new OeeCalculationInput(
            record.PlannedTimeMinutes,
            record.RunTimeMinutes,
            record.StopTimeMinutes,
            record.TargetQty,
            record.TotalQty,
            record.GoodQty,
            record.ScrapQty));

        return new(
            record.RecordTime,
            record.PlannedTimeMinutes,
            record.RunTimeMinutes,
            record.StopTimeMinutes,
            record.TargetQty,
            record.TotalQty,
            record.GoodQty,
            record.ScrapQty,
            result.Availability,
            result.Performance,
            result.Quality,
            result.Oee,
            result.OeeStatus,
            result.AvailabilityStatus,
            result.PerformanceStatus,
            result.QualityStatus);
    }
}
