using MES.Domain.Common;

namespace MES.Domain.MasterData;

public class Material : AuditableEntity, IAggregateRoot
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Uom { get; set; } = string.Empty;
    public string MaterialType { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
