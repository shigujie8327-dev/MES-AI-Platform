using MES.Domain.Common;
using MES.Domain.Organization;

namespace MES.Domain.Production;

public class Shift : AuditableEntity, IAggregateRoot
{
    public Guid PlantId { get; set; }
    public Plant Plant { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public bool IsNightShift { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<ShiftCalendar> Calendars { get; set; } = new List<ShiftCalendar>();
}
