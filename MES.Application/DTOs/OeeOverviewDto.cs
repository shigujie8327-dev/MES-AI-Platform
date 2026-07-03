using MES.Application.Models.Calculations;

namespace MES.Application.DTOs;

public sealed record OeeOverviewDto(
    DateTime RecordTime,
    int PlannedTimeMinutes,
    int RunTimeMinutes,
    int StopTimeMinutes,
    decimal TargetQty,
    decimal TotalQty,
    decimal GoodQty,
    decimal ScrapQty,
    decimal Availability,
    decimal Performance,
    decimal Quality,
    decimal Oee,
    KpiHealthStatus OeeStatus,
    KpiHealthStatus AvailabilityStatus,
    KpiHealthStatus PerformanceStatus,
    KpiHealthStatus QualityStatus);
