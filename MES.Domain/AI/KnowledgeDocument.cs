using MES.Domain.Common;

namespace MES.Domain.AI;

public class KnowledgeDocument : AuditableEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? ContentType { get; set; }
    public string? StoragePath { get; set; }
    public string Status { get; set; } = "Pending";
    public int ChunkCount { get; set; }
    public DateTime? IndexedAt { get; set; }
}
