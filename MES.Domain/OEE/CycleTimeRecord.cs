using MES.Domain.Common;
using MES.Domain.Production;

namespace MES.Domain.OEE;

public class CycleTimeRecord : AuditableEntity
{
    public Guid ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;

    public DateTime RecordTime { get; set; }
    public int TargetCycleTimeSeconds { get; set; }
    public int ActualCycleTimeSeconds { get; set; }
    public int OperatorCount { get; set; }
    public string? Remarks { get; set; }
}
