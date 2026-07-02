using MES.Domain.Common;
using MES.Domain.Production;

namespace MES.Domain.Dashboard;

public class LineStatusSnapshot : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;

    public DateTime SnapshotTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public int IssuesCount { get; set; }
    public int ExceptionsCount { get; set; }
    public int MaintenanceRequests { get; set; }
    public int CurrentManPower { get; set; }
}
