using MES.Domain.Common;
using MES.Domain.Production;

namespace MES.Domain.Dashboard;

public class KpiSummary : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;

    public Guid? ShiftId { get; set; }
    public Shift? Shift { get; set; }

    public DateTime Date { get; set; }
    public decimal Productivity { get; set; }
    public decimal Fttq { get; set; }
    public string? LastChangeoverDuration { get; set; }
    public string? AvgChangeoverDuration { get; set; }
    public int? AvgLotSize { get; set; }
}
