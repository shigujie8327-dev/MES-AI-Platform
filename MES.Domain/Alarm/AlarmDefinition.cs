using MES.Domain.Common;

namespace MES.Domain.Alarm;

public class AlarmDefinition : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AlarmLevel { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PossibleCause { get; set; }
    public string? RecommendedAction { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<AlarmEvent> AlarmEvents { get; set; } = new List<AlarmEvent>();
}
