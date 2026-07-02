namespace MES.Application.DTOs;

public sealed record HourlyProductionDto(
    DateTime PeriodStart,
    DateTime PeriodEnd,
    string HourLabel,
    decimal TargetQty,
    decimal ActualQty,
    decimal GoodQty,
    decimal ScrapQty);
