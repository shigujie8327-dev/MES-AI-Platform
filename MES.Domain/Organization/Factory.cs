using MES.Domain.Common;

namespace MES.Domain.Organization;

public class Factory : AuditableEntity, IAggregateRoot
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Plant> Plants { get; set; } = new List<Plant>();
}
