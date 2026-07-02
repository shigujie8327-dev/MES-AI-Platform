using MES.Domain.Common;

namespace MES.Domain.Organization;

public class WorkCenter : AuditableEntity, IAggregateRoot
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Machine> Machines { get; set; } = new List<Machine>();
}
