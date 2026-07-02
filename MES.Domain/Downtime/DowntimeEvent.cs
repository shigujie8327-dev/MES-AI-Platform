using MES.Domain.Common;
using MES.Domain.Organization;
using MES.Domain.Production;

namespace MES.Domain.Downtime;

public class DowntimeEvent : AuditableEntity
{
    public Guid ProductionRunId { get; set; }
    public ProductionRun ProductionRun { get; set; } = null!;
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public Guid? MachineId { get; set; }
    public Machine? Machine { get; set; }
    public Guid ShiftCalendarId { get; set; }
    public ShiftCalendar ShiftCalendar { get; set; } = null!;
    public Guid? DowntimeReasonId { get; set; }
    public DowntimeReason? DowntimeReason { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsPlanned { get; set; }
    public string? Comment { get; set; }
}
