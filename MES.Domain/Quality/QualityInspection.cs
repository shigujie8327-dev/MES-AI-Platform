using MES.Domain.Common;
using MES.Domain.MasterData;
using MES.Domain.Production;

namespace MES.Domain.Quality;

public class QualityInspection : BaseEntity
{
    public Guid ProductionRunId { get; set; }
    public ProductionRun ProductionRun { get; set; } = null!;
    public Guid? OperationId { get; set; }
    public Guid MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public Guid? InspectorId { get; set; }
    public DateTime InspectionTime { get; set; }
    public string Result { get; set; } = string.Empty;
    public decimal QtyInspected { get; set; }
    public decimal QtyDefective { get; set; }
    public string? Comment { get; set; }
    public ICollection<DefectRecord> DefectRecords { get; set; } = new List<DefectRecord>();
}
