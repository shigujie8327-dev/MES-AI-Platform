using MES.Domain.Entities;

namespace MES.Domain.Repositories;

public interface IWorkItemRepository
{
    Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WorkItem> AddAsync(WorkItem workItem, CancellationToken cancellationToken = default);
}
