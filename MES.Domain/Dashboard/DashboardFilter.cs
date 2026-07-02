namespace MES.Domain.Dashboard;

public sealed record DashboardFilter(
    Guid? ProductionLineId,
    Guid? ShiftId,
    DateTime? From,
    DateTime? To,
    string? Status = null);
