using MES.Domain.Common;
using MES.Domain.Downtime;
using MES.Domain.Dashboard;
using MES.Domain.OEE;

namespace MES.Domain.Production;

public class ProductionLine : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Area { get; set; }
    public int? TargetCycleTimeSeconds { get; set; }
    public int? StandardManPower { get; set; }
    public string? CurrentStatus { get; set; }

    public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
    public ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();
    public ICollection<OeeMetrics> OeeMetrics { get; set; } = new List<OeeMetrics>();
    public ICollection<LineStatusSnapshot> LineStatusSnapshots { get; set; } = new List<LineStatusSnapshot>();
    public ICollection<CycleTimeRecord> CycleTimeRecords { get; set; } = new List<CycleTimeRecord>();
    public ICollection<DowntimeEvent> DowntimeEvents { get; set; } = new List<DowntimeEvent>();
    public ICollection<KpiSummary> KpiSummaries { get; set; } = new List<KpiSummary>();
}
