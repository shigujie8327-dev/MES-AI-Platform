namespace MES.Application.DTOs;

public sealed record DowntimeGanttDto(
    Guid Id,
    string? MachineCode,
    string? ReasonCode,
    string? ReasonName,
    DateTime StartTime,
    DateTime? EndTime,
    string StartLabel,
    string? EndLabel,
    int DurationMinutes,
    string DowntimeType,
    bool IsPlanned,
    string? Comment);
