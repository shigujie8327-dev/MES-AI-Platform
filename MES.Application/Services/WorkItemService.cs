using MES.Application.Interfaces;
using MES.Application.Models;
using MES.Domain.Entities;
using MES.Domain.Repositories;

namespace MES.Application.Services;

public class WorkItemService : IWorkItemService
{
    private readonly IWorkItemRepository _repository;

    public WorkItemService(IWorkItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<WorkItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return items.Select(MapToDto).ToList();
    }

    public async Task<WorkItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : MapToDto(item);
    }

    public async Task<WorkItemDto> CreateAsync(CreateWorkItemRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new WorkItem
        {
            Code = request.Code,
            Description = request.Description,
            IsCompleted = false
        };

        var created = await _repository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    private static WorkItemDto MapToDto(WorkItem entity) =>
        new(entity.Id, entity.Code, entity.Description, entity.IsCompleted, entity.CreatedAtUtc);
}
