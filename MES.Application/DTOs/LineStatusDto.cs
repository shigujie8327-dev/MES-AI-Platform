namespace MES.Application.DTOs;

public sealed record LineStatusDto(
    DateTime SnapshotTime,
    string Status,
    int StatusDurationMinutes,
    decimal CycleTimeTargetSeconds,
    decimal CycleTimeActualSeconds,
    int ManPowerTarget,
    int ManPowerActual,
    int IssuesCount,
    int ExceptionsCount,
    int MaintenanceRequestCount);
