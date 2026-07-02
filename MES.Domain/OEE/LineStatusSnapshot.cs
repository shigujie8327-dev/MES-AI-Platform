using MES.Domain.Common;
using MES.Domain.Organization;
using MES.Domain.Production;

namespace MES.Domain.OEE;

public class LineStatusSnapshot : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public Guid? ProductionRunId { get; set; }
    public ProductionRun? ProductionRun { get; set; }
    public Guid ShiftCalendarId { get; set; }
    public ShiftCalendar ShiftCalendar { get; set; } = null!;
    public DateTime SnapshotTime { get; set; }
    public string Status { get; set; } = "Unknown";
    public int StatusDurationMinutes { get; set; }
    public decimal CycleTimeTargetSeconds { get; set; }
    public decimal CycleTimeActualSeconds { get; set; }
    public int ManPowerTarget { get; set; }
    public int ManPowerActual { get; set; }
    public int IssuesCount { get; set; }
    public int ExceptionsCount { get; set; }
    public int MaintenanceRequestCount { get; set; }
}
