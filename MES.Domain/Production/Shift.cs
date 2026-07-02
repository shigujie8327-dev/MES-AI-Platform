using MES.Domain.Common;
using MES.Domain.Dashboard;
using MES.Domain.Downtime;
using MES.Domain.OEE;

namespace MES.Domain.Production;

public class Shift : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;
    public string ShiftName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public DateTime Date { get; set; }

    public ICollection<OeeMetrics> OeeMetrics { get; set; } = new List<OeeMetrics>();
    public ICollection<DowntimeEvent> DowntimeEvents { get; set; } = new List<DowntimeEvent>();
    public ICollection<KpiSummary> KpiSummaries { get; set; } = new List<KpiSummary>();
}
