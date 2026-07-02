using MES.Domain.Common;
using MES.Domain.Production;

namespace MES.Domain.Downtime;

public class DowntimeEvent : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;

    public Guid? ShiftId { get; set; }
    public Shift? Shift { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public string DowntimeType { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? CreatedBy { get; set; }
}
