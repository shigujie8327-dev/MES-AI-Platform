namespace MES.Application.Models.Calculations;

public sealed record OeeCalculationInput(
    int PlannedTimeMinutes,
    int RunTimeMinutes,
    int StopTimeMinutes,
    decimal TargetQty,
    decimal TotalQty,
    decimal GoodQty,
    decimal ScrapQty);
