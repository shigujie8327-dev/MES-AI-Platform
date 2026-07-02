using MES.Domain.Common;

namespace MES.Domain.Production;

public class ProductionOrder : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public Guid MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public string ProductionVersion { get; set; } = string.Empty;
    public DateTime PlannedStart { get; set; }
    public DateTime? ActualStart { get; set; }
    public int PlannedQuantity { get; set; }
    public int ActualQuantity { get; set; }
    public int GoodQuantity { get; set; }
    public int ScrapQuantity { get; set; }
    public int ItemsPerHu { get; set; }
    public string? Status { get; set; }
}
