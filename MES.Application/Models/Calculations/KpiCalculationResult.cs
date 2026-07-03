namespace MES.Application.Models.Calculations;

public sealed record KpiCalculationResult(
    decimal Productivity,
    decimal Fttq,
    decimal LastShiftQty,
    decimal AvgLotSizeWeek,
    int LastChangeoverMinutes,
    int AvgChangeoverMinutesWeek);
