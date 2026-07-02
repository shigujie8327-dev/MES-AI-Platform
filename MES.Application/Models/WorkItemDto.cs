namespace MES.Application.Models;

public record WorkItemDto(Guid Id, string Code, string Description, bool IsCompleted, DateTime CreatedAtUtc);
