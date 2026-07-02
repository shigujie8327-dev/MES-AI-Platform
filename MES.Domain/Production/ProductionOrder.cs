using MES.Domain.Common;
using MES.Domain.MasterData;

namespace MES.Domain.Production;

public class ProductionOrder : AuditableEntity, IAggregateRoot
{
    public string OrderNo { get; set; } = string.Empty;
    public Guid MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public Guid? RoutingId { get; set; }
    public decimal Quantity { get; set; }
    public string Uom { get; set; } = string.Empty;
    public string Status { get; set; } = "Planned";
    public DateTime? PlannedStartTime { get; set; }
    public DateTime? PlannedEndTime { get; set; }
    public ICollection<ProductionRun> ProductionRuns { get; set; } = new List<ProductionRun>();
}
