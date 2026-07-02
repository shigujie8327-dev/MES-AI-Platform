using MES.Domain.Entities;
using MES.Domain.Repositories;

namespace MES.Infrastructure.Repositories;

public class InMemoryWorkItemRepository : IWorkItemRepository
{
    private readonly List<WorkItem> _items = new();

    public InMemoryWorkItemRepository()
    {
        _items.Add(new WorkItem
        {
            Code = "MES-1001",
            Description = "Sample work item for MES AI Copilot",
            IsCompleted = false
        });
    }

    public Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<WorkItem>>(_items.ToList());
    }

    public Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<WorkItem> AddAsync(WorkItem workItem, CancellationToken cancellationToken = default)
    {
        _items.Add(workItem);
        return Task.FromResult(workItem);
    }
}
