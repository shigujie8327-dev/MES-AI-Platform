using MES.Domain.Common;

namespace MES.Domain.Quality;

public class DefectReason : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<DefectRecord> DefectRecords { get; set; } = new List<DefectRecord>();
}
