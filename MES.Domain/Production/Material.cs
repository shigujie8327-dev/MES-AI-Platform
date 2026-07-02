using MES.Domain.Common;

namespace MES.Domain.Production;

public class Material : AuditableEntity
{
    public string MaterialNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public string? Specification { get; set; }

    public ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();
}
