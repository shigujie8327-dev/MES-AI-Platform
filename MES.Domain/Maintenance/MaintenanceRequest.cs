using MES.Domain.Common;
using MES.Domain.Organization;
using MES.Domain.Production;

namespace MES.Domain.Maintenance;

public class MaintenanceRequest : BaseEntity
{
    public Guid MachineId { get; set; }
    public Machine Machine { get; set; } = null!;
    public Guid? ProductionRunId { get; set; }
    public ProductionRun? ProductionRun { get; set; }
    public Guid? RequestedById { get; set; }
    public DateTime RequestTime { get; set; }
    public string RequestType { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? ClosedTime { get; set; }
    public ICollection<MaintenanceWorkOrder> WorkOrders { get; set; } = new List<MaintenanceWorkOrder>();
}
