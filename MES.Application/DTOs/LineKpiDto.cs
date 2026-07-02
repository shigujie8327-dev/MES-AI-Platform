namespace MES.Application.DTOs;

public sealed record LineKpiDto(
    DateTime SnapshotTime,
    decimal Productivity,
    decimal Fttq,
    decimal LastShiftQty,
    decimal AvgLotSizeWeek,
    int LastChangeoverMinutes,
    int AvgChangeoverMinutesWeek);
