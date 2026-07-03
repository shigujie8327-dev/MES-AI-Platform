namespace MES.Application.Models.Calculations;

public sealed record OeeCalculationResult(
    decimal Availability,
    decimal Performance,
    decimal Quality,
    decimal Oee,
    KpiHealthStatus OeeStatus,
    KpiHealthStatus AvailabilityStatus,
    KpiHealthStatus PerformanceStatus,
    KpiHealthStatus QualityStatus);
