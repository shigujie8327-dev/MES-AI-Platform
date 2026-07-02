using MES.Application.Models;

namespace MES.Application.Interfaces;

public interface IWorkItemService
{
    Task<IReadOnlyList<WorkItemDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WorkItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WorkItemDto> CreateAsync(CreateWorkItemRequest request, CancellationToken cancellationToken = default);
}
