using MES.Domain.Common;

namespace MES.Domain.AI;

public class ChatSession : AuditableEntity, IAggregateRoot
{
    public string Title { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime? LastMessageAt { get; set; }

    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}
