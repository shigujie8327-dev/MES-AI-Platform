using MES.Domain.Common;
using MES.Domain.Organization;

namespace MES.Domain.Production;

public class ProductionRun : AuditableEntity, IAggregateRoot
{
    public string RunNo { get; set; } = string.Empty;
    public Guid ProductionOrderId { get; set; }
    public ProductionOrder ProductionOrder { get; set; } = null!;
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public Guid? MachineId { get; set; }
    public Machine? Machine { get; set; }
    public Guid ShiftCalendarId { get; set; }
    public ShiftCalendar ShiftCalendar { get; set; } = null!;
    public string ProductionVersion { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal TargetQty { get; set; }
    public decimal TotalQty { get; set; }
    public decimal GoodQty { get; set; }
    public decimal ScrapQty { get; set; }
    public string Status { get; set; } = "Running";
}
