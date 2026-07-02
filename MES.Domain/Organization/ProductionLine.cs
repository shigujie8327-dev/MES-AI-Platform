using MES.Domain.Common;

namespace MES.Domain.Organization;

public class ProductionLine : AuditableEntity, IAggregateRoot
{
    public Guid PlantId { get; set; }
    public Plant Plant { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CurrentStatus { get; set; } = "Unknown";
    public bool IsActive { get; set; } = true;
    public ICollection<WorkCenter> WorkCenters { get; set; } = new List<WorkCenter>();
    public ICollection<Machine> Machines { get; set; } = new List<Machine>();
}
