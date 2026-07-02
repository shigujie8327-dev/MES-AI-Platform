using MES.Domain.Entities;
using MES.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MES.Infrastructure.Repositories;

public class EfCoreWorkItemRepository : IWorkItemRepository
{
    private readonly MesDbContext _context;

    public EfCoreWorkItemRepository(MesDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.WorkItems.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.WorkItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<WorkItem> AddAsync(WorkItem workItem, CancellationToken cancellationToken = default)
    {
        _context.WorkItems.Add(workItem);
        await _context.SaveChangesAsync(cancellationToken);
        return workItem;
    }
}
