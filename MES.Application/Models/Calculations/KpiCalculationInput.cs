namespace MES.Application.Models.Calculations;

public sealed record KpiCalculationInput(
    decimal TargetQty,
    decimal TotalQty,
    decimal GoodQty,
    decimal LastShiftQty,
    decimal AvgLotSizeWeek,
    int LastChangeoverMinutes,
    int AvgChangeoverMinutesWeek);
