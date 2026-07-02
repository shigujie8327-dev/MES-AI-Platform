using MES.Domain.Common;
using MES.Domain.Organization;

namespace MES.Domain.Production;

public class HourlyProduction : AuditableEntity
{
    public Guid ProductionRunId { get; set; }
    public ProductionRun ProductionRun { get; set; } = null!;
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public Guid? MachineId { get; set; }
    public Machine? Machine { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public decimal TargetQty { get; set; }
    public decimal ActualQty { get; set; }
    public decimal GoodQty { get; set; }
    public decimal ScrapQty { get; set; }
}
