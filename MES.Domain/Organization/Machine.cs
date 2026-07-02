using MES.Domain.Common;

namespace MES.Domain.Organization;

public class Machine : AuditableEntity, IAggregateRoot
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public Guid? WorkCenterId { get; set; }
    public WorkCenter? WorkCenter { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string Status { get; set; } = "Unknown";
    public bool IsActive { get; set; } = true;
}
