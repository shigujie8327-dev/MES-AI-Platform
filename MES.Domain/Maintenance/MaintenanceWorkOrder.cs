using MES.Domain.Common;

namespace MES.Domain.Maintenance;

public class MaintenanceWorkOrder : BaseEntity
{
    public Guid MaintenanceRequestId { get; set; }
    public MaintenanceRequest MaintenanceRequest { get; set; } = null!;
    public Guid? AssignedToId { get; set; }
    public string WorkOrderNo { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? PlannedStartTime { get; set; }
    public DateTime? PlannedEndTime { get; set; }
    public DateTime? ActualStartTime { get; set; }
    public DateTime? ActualEndTime { get; set; }
    public string? Resolution { get; set; }
}
