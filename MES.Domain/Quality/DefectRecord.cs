using MES.Domain.Common;

namespace MES.Domain.Quality;

public class DefectRecord : BaseEntity
{
    public Guid QualityInspectionId { get; set; }
    public QualityInspection QualityInspection { get; set; } = null!;
    public Guid? DefectReasonId { get; set; }
    public DefectReason? DefectReason { get; set; }
    public string DefectCode { get; set; } = string.Empty;
    public string DefectType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Severity { get; set; } = string.Empty;
    public string? Comment { get; set; }
}
