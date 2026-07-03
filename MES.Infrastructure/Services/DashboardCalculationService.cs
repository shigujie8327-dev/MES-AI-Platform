using MES.Application.Interfaces;
using MES.Application.Models.Calculations;
using MES.Domain.OEE;
using Microsoft.EntityFrameworkCore;

namespace MES.Infrastructure.Services;

public sealed class DashboardCalculationService(
    AppDbContext dbContext,
    IOeeCalculationService oeeCalculationService,
    IKpiCalculationService kpiCalculationService) : IDashboardCalculationService
{
    public async Task<DashboardCalculationResult?> RecalculateAsync(
        Guid productionRunId,
        CancellationToken cancellationToken = default)
    {
        var run = await dbContext.ProductionRuns
            .Include(x => x.ProductionOrder)
            .Include(x => x.ProductionLine)
            .Include(x => x.ShiftCalendar)
            .FirstOrDefaultAsync(x => x.Id == productionRunId, cancellationToken);

        if (run is null)
        {
            return null;
        }

        var hourly = await dbContext.HourlyProductions
            .Where(x => x.ProductionRunId == productionRunId)
            .OrderBy(x => x.PeriodStart)
            .ToListAsync(cancellationToken);

        var downtimes = await dbContext.DowntimeEvents
            .Include(x => x.DowntimeReason)
            .Where(x => x.ProductionRunId == productionRunId)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        var recalculatedAt = DateTime.UtcNow;
        var plannedTimeMinutes = CalculateMinutes(
            run.ShiftCalendar.StartDateTime,
            run.ShiftCalendar.EndDateTime);
        var stopTimeMinutes = Math.Min(
            plannedTimeMinutes,
            downtimes.Sum(GetDowntimeDurationMinutes));
        var runTimeMinutes = Math.Max(0, plannedTimeMinutes - stopTimeMinutes);

        var targetQty = hourly.Count > 0 ? hourly.Sum(x => x.TargetQty) : run.TargetQty;
        if (targetQty <= 0)
        {
            targetQty = run.ProductionOrder.Quantity;
        }

        var totalQty = hourly.Count > 0 ? hourly.Sum(x => x.ActualQty) : run.TotalQty;
        var goodQty = hourly.Count > 0 ? hourly.Sum(x => x.GoodQty) : run.GoodQty;
        var scrapQty = hourly.Count > 0 ? hourly.Sum(x => x.ScrapQty) : run.ScrapQty;

        var oee = oeeCalculationService.Calculate(new OeeCalculationInput(
            plannedTimeMinutes,
            runTimeMinutes,
            stopTimeMinutes,
            targetQty,
            totalQty,
            goodQty,
            scrapQty));

        var previousRun = await dbContext.ProductionRuns.AsNoTracking()
            .Where(x => x.ProductionLineId == run.ProductionLineId
                && x.StartTime < run.StartTime)
            .OrderByDescending(x => x.StartTime)
            .FirstOrDefaultAsync(cancellationToken);
        var lastShiftQty = 0m;
        if (previousRun is not null)
        {
            var previousHourlyQty = await dbContext.HourlyProductions.AsNoTracking()
                .Where(x => x.ProductionRunId == previousRun.Id)
                .Select(x => (decimal?)x.ActualQty)
                .SumAsync(cancellationToken);
            lastShiftQty = previousHourlyQty ?? previousRun.TotalQty;
        }

        var weekStart = run.ShiftCalendar.StartDateTime.AddDays(-7);
        var weeklyLotSizes = await dbContext.ProductionRuns.AsNoTracking()
            .Where(x => x.ProductionLineId == run.ProductionLineId
                && x.StartTime >= weekStart
                && x.StartTime <= run.ShiftCalendar.EndDateTime)
            .Select(x => new { x.Id, x.TotalQty })
            .ToListAsync(cancellationToken);
        if (weeklyLotSizes.Count == 0)
        {
            // The current run should normally be present, but retain a safe fallback.
            weeklyLotSizes.Add(new { run.Id, TotalQty = totalQty });
        }
        var avgLotSizeWeek = weeklyLotSizes
            .Average(x => x.Id == run.Id ? totalQty : x.TotalQty);

        // TODO: Replace this proxy with ChangeoverEvent queries when that Sprint 2B entity exists.
        var weeklyChangeovers = await dbContext.DowntimeEvents.AsNoTracking()
            .Include(x => x.DowntimeReason)
            .Where(x => x.ProductionLineId == run.ProductionLineId
                && x.StartTime >= weekStart
                && x.StartTime <= run.ShiftCalendar.EndDateTime
                && x.DowntimeReason != null
                && x.DowntimeReason.Code == "CHANGEOVER")
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);
        var lastChangeoverMinutes = weeklyChangeovers.Count > 0
            ? GetDowntimeDurationMinutes(weeklyChangeovers[^1])
            : 0;
        var avgChangeoverMinutesWeek = weeklyChangeovers.Count > 0
            ? (int)Math.Round(weeklyChangeovers.Average(GetDowntimeDurationMinutes), MidpointRounding.AwayFromZero)
            : 0;

        var kpi = kpiCalculationService.Calculate(new KpiCalculationInput(
            targetQty,
            totalQty,
            goodQty,
            lastShiftQty,
            avgLotSizeWeek,
            lastChangeoverMinutes,
            avgChangeoverMinutesWeek));

        await UpsertOeeRecordAsync(run.Id, recalculatedAt, plannedTimeMinutes, runTimeMinutes,
            stopTimeMinutes, targetQty, totalQty, goodQty, scrapQty, oee, cancellationToken);
        await UpsertKpiSummaryAsync(run.Id, recalculatedAt, kpi, cancellationToken);
        await UpsertLineStatusAsync(run.Id, recalculatedAt, plannedTimeMinutes, runTimeMinutes,
            targetQty, totalQty, scrapQty, downtimes, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new DashboardCalculationResult(
            run.Id,
            recalculatedAt,
            oee.Availability,
            oee.Performance,
            oee.Quality,
            oee.Oee);
    }

    private async Task UpsertOeeRecordAsync(
        Guid productionRunId,
        DateTime recalculatedAt,
        int plannedTimeMinutes,
        int runTimeMinutes,
        int stopTimeMinutes,
        decimal targetQty,
        decimal totalQty,
        decimal goodQty,
        decimal scrapQty,
        OeeCalculationResult calculation,
        CancellationToken cancellationToken)
    {
        var run = await dbContext.ProductionRuns.FindAsync([productionRunId], cancellationToken);
        var record = await dbContext.OeeRecords
            .Where(x => x.ProductionRunId == productionRunId)
            .OrderByDescending(x => x.RecordTime)
            .FirstOrDefaultAsync(cancellationToken);

        if (record is null)
        {
            record = new OeeRecord
            {
                ProductionRunId = productionRunId,
                ProductionLineId = run!.ProductionLineId,
                MachineId = run.MachineId,
                ShiftCalendarId = run.ShiftCalendarId,
                CreatedBy = "DashboardCalculationService"
            };
            dbContext.OeeRecords.Add(record);
        }

        record.RecordTime = recalculatedAt;
        record.PlannedTimeMinutes = plannedTimeMinutes;
        record.RunTimeMinutes = runTimeMinutes;
        record.StopTimeMinutes = stopTimeMinutes;
        record.TargetQty = targetQty;
        record.TotalQty = totalQty;
        record.GoodQty = goodQty;
        record.ScrapQty = scrapQty;
        record.Availability = calculation.Availability;
        record.Performance = calculation.Performance;
        record.Quality = calculation.Quality;
        record.Oee = calculation.Oee;
        record.UpdatedAt = recalculatedAt;
        record.UpdatedBy = "DashboardCalculationService";
    }

    private async Task UpsertKpiSummaryAsync(
        Guid productionRunId,
        DateTime recalculatedAt,
        KpiCalculationResult calculation,
        CancellationToken cancellationToken)
    {
        var run = await dbContext.ProductionRuns.FindAsync([productionRunId], cancellationToken);
        var summary = await dbContext.KpiSummaries
            .Where(x => x.ProductionRunId == productionRunId)
            .OrderByDescending(x => x.SnapshotTime)
            .FirstOrDefaultAsync(cancellationToken);

        if (summary is null)
        {
            summary = new KpiSummary
            {
                ProductionRunId = productionRunId,
                ProductionLineId = run!.ProductionLineId,
                ShiftCalendarId = run.ShiftCalendarId,
                CreatedBy = "DashboardCalculationService"
            };
            dbContext.KpiSummaries.Add(summary);
        }

        summary.SnapshotTime = recalculatedAt;
        summary.Productivity = calculation.Productivity;
        summary.Fttq = calculation.Fttq;
        summary.LastShiftQty = calculation.LastShiftQty;
        summary.AvgLotSizeWeek = calculation.AvgLotSizeWeek;
        summary.LastChangeoverMinutes = calculation.LastChangeoverMinutes;
        summary.AvgChangeoverMinutesWeek = calculation.AvgChangeoverMinutesWeek;
        summary.UpdatedAt = recalculatedAt;
        summary.UpdatedBy = "DashboardCalculationService";
    }

    private async Task UpsertLineStatusAsync(
        Guid productionRunId,
        DateTime recalculatedAt,
        int plannedTimeMinutes,
        int runTimeMinutes,
        decimal targetQty,
        decimal totalQty,
        decimal scrapQty,
        IReadOnlyCollection<MES.Domain.Downtime.DowntimeEvent> downtimes,
        CancellationToken cancellationToken)
    {
        var run = await dbContext.ProductionRuns
            .Include(x => x.ProductionLine)
            .FirstAsync(x => x.Id == productionRunId, cancellationToken);
        var snapshot = await dbContext.LineStatusSnapshots
            .Where(x => x.ProductionRunId == productionRunId)
            .OrderByDescending(x => x.SnapshotTime)
            .FirstOrDefaultAsync(cancellationToken);

        if (snapshot is null)
        {
            snapshot = new LineStatusSnapshot
            {
                ProductionRunId = productionRunId,
                ProductionLineId = run.ProductionLineId,
                ShiftCalendarId = run.ShiftCalendarId,
                CreatedBy = "DashboardCalculationService"
            };
            dbContext.LineStatusSnapshots.Add(snapshot);
        }

        var activeDowntime = downtimes.Any(x =>
            x.StartTime <= recalculatedAt && (!x.EndTime.HasValue || x.EndTime > recalculatedAt));
        snapshot.SnapshotTime = recalculatedAt;
        snapshot.Status = activeDowntime ? "Stopped" : run.Status;
        snapshot.StatusDurationMinutes = CalculateMinutes(run.StartTime, run.EndTime ?? recalculatedAt);
        snapshot.CycleTimeTargetSeconds = targetQty > 0
            ? decimal.Round(plannedTimeMinutes * 60m / targetQty, 3, MidpointRounding.AwayFromZero)
            : 0m;
        snapshot.CycleTimeActualSeconds = totalQty > 0
            ? decimal.Round(runTimeMinutes * 60m / totalQty, 3, MidpointRounding.AwayFromZero)
            : 0m;
        // TODO: Populate manpower when a staffing source model exists.
        snapshot.ManPowerTarget = 0;
        snapshot.ManPowerActual = 0;
        snapshot.IssuesCount = downtimes.Count(x => !x.IsPlanned);
        snapshot.ExceptionsCount = scrapQty > 0 ? 1 : 0;
        snapshot.MaintenanceRequestCount = downtimes.Count(x =>
            string.Equals(x.DowntimeReason?.Category, "Maintenance", StringComparison.OrdinalIgnoreCase));
        snapshot.UpdatedAt = recalculatedAt;
        snapshot.UpdatedBy = "DashboardCalculationService";

        run.ProductionLine.CurrentStatus = snapshot.Status;
        run.ProductionLine.UpdatedAt = recalculatedAt;
        run.ProductionLine.UpdatedBy = "DashboardCalculationService";
    }

    private static int CalculateMinutes(DateTime start, DateTime end) =>
        Math.Max(0, (int)Math.Round((end - start).TotalMinutes, MidpointRounding.AwayFromZero));

    private static int GetDowntimeDurationMinutes(MES.Domain.Downtime.DowntimeEvent downtime) =>
        downtime.DurationMinutes > 0
            ? downtime.DurationMinutes
            : downtime.EndTime.HasValue
                ? CalculateMinutes(downtime.StartTime, downtime.EndTime.Value)
                : 0;
}
