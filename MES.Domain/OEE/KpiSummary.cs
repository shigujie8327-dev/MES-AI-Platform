using MES.Domain.Common;
using MES.Domain.Organization;
using MES.Domain.Production;

namespace MES.Domain.OEE;

public class KpiSummary : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public Guid? ProductionRunId { get; set; }
    public ProductionRun? ProductionRun { get; set; }
    public Guid ShiftCalendarId { get; set; }
    public ShiftCalendar ShiftCalendar { get; set; } = null!;
    public DateTime SnapshotTime { get; set; }
    public decimal Productivity { get; set; }
    public decimal Fttq { get; set; }
    public decimal LastShiftQty { get; set; }
    public decimal AvgLotSizeWeek { get; set; }
    public int LastChangeoverMinutes { get; set; }
    public int AvgChangeoverMinutesWeek { get; set; }
}
