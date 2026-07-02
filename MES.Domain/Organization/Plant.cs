using MES.Domain.Common;
using MES.Domain.Production;

namespace MES.Domain.Organization;

public class Plant : AuditableEntity, IAggregateRoot
{
    public Guid FactoryId { get; set; }
    public Factory Factory { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string TimeZone { get; set; } = "UTC";
    public bool IsActive { get; set; } = true;
    public ICollection<ProductionLine> ProductionLines { get; set; } = new List<ProductionLine>();
    public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
    public ICollection<ShiftCalendar> ShiftCalendars { get; set; } = new List<ShiftCalendar>();
}
