namespace MES.Application.DTOs;

public sealed record DashboardFiltersDto(
    IReadOnlyList<DashboardLineOptionDto> Lines,
    IReadOnlyList<DashboardShiftOptionDto> Shifts,
    Guid? DefaultLineId,
    Guid? DefaultShiftCalendarId);

public sealed record DashboardLineOptionDto(
    Guid Id,
    string Code,
    string Name);

public sealed record DashboardShiftOptionDto(
    Guid ShiftCalendarId,
    Guid ShiftId,
    string Code,
    string Name,
    DateOnly WorkDate,
    DateTime StartDateTime,
    DateTime EndDateTime);
