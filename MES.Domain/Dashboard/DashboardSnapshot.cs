using MES.Domain.Common;

namespace MES.Domain.Dashboard;

public class DashboardSnapshot : AuditableEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public DateTime CapturedAt { get; set; } = DateTime.UtcNow;
    public DashboardFilter Filter { get; set; } = new(null, null, null, null);
    public string DataJson { get; set; } = "{}";
}
