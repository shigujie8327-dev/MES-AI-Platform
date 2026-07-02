using MES.Domain.Common;

namespace MES.Domain.AI;

public class ChatMessage : AuditableEntity
{
    public Guid ChatSessionId { get; set; }
    public ChatSession ChatSession { get; set; } = null!;

    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Model { get; set; }
    public int? TokenCount { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
