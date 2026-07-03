using MES.Domain.Common;
using MES.Domain.Organization;
using MES.Domain.Production;

namespace MES.Domain.Alarm;

public class AlarmEvent : BaseEntity
{
    public Guid? AlarmDefinitionId { get; set; }
    public AlarmDefinition? AlarmDefinition { get; set; }
    public Guid MachineId { get; set; }
    public Machine Machine { get; set; } = null!;
    public Guid? ProductionRunId { get; set; }
    public ProductionRun? ProductionRun { get; set; }
    public DateTime AlarmTime { get; set; }
    public DateTime? ClearedTime { get; set; }
    public string AlarmCode { get; set; } = string.Empty;
    public string AlarmLevel { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsAcknowledged { get; set; }
    public Guid? AcknowledgedById { get; set; }
    public DateTime? AcknowledgedTime { get; set; }
}
