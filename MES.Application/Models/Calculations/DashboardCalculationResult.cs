namespace MES.Application.Models.Calculations;

public sealed record DashboardCalculationResult(
    Guid ProductionRunId,
    DateTime RecalculatedAt,
    decimal Availability,
    decimal Performance,
    decimal Quality,
    decimal Oee);
