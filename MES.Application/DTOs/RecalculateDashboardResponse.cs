namespace MES.Application.DTOs;

public sealed record RecalculateDashboardResponse(
    Guid ProductionRunId,
    DateTime RecalculatedAt,
    decimal Availability,
    decimal Performance,
    decimal Quality,
    decimal Oee,
    string Message);
