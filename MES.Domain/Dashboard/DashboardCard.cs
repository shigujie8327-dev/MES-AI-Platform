using MES.Domain.Common;

namespace MES.Domain.Dashboard;

public class DashboardCard : AuditableEntity, IAggregateRoot
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Metric { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; } = true;
}
