using MES.Domain.Common;
using MES.Domain.Organization;
using MES.Domain.Production;

namespace MES.Domain.OEE;

public class OeeRecord : AuditableEntity
{
    public Guid ProductionRunId { get; set; }
    public ProductionRun ProductionRun { get; set; } = null!;
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public Guid? MachineId { get; set; }
    public Machine? Machine { get; set; }
    public Guid ShiftCalendarId { get; set; }
    public ShiftCalendar ShiftCalendar { get; set; } = null!;
    public DateTime RecordTime { get; set; }
    public int PlannedTimeMinutes { get; set; }
    public int RunTimeMinutes { get; set; }
    public int StopTimeMinutes { get; set; }
    public decimal TargetQty { get; set; }
    public decimal TotalQty { get; set; }
    public decimal GoodQty { get; set; }
    public decimal ScrapQty { get; set; }
    public decimal Availability { get; set; }
    public decimal Performance { get; set; }
    public decimal Quality { get; set; }
    public decimal Oee { get; set; }
}
