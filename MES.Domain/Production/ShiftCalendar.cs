using MES.Domain.Common;
using MES.Domain.Organization;

namespace MES.Domain.Production;

public class ShiftCalendar : AuditableEntity, IAggregateRoot
{
    public Guid PlantId { get; set; }
    public Plant Plant { get; set; } = null!;
    public Guid ShiftId { get; set; }
    public Shift Shift { get; set; } = null!;
    public DateOnly WorkDate { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
}
