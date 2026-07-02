namespace MES.Application.DTOs;

public sealed record LineOverviewDto(
    Guid LineId,
    Guid ShiftCalendarId,
    Guid ProductionRunId,
    string LineCode,
    string LineName,
    string ShiftName,
    DateOnly WorkDate,
    string MaterialNumber,
    string MaterialDescription,
    string ProductionVersion,
    DateTime StartTime,
    DateTime? EndTime,
    OeeOverviewDto Oee,
    LineStatusDto LineStatus,
    LineKpiDto Kpi,
    IReadOnlyList<HourlyProductionDto> HourlyProduction,
    IReadOnlyList<DowntimeGanttDto> DowntimeEvents);
