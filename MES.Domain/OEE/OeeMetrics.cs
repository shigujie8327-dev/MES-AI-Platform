using MES.Domain.Common;
using MES.Domain.Production;

namespace MES.Domain.OEE;

public class OeeMetrics : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;

    public Guid? ShiftId { get; set; }
    public Shift? Shift { get; set; }

    public DateTime RecordTime { get; set; }
    public int PlannedTimeMinutes { get; set; }
    public int RunTimeMinutes { get; set; }
    public int StopTimeMinutes { get; set; }
    public decimal Availability { get; set; }
    public decimal Performance { get; set; }
    public decimal Quality { get; set; }
    public decimal Oee { get; set; }
    public int TargetQuantity { get; set; }
    public int ActualQuantity { get; set; }
    public int GoodQuantity { get; set; }
    public int ScrapQuantity { get; set; }
}
