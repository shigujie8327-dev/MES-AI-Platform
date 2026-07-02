using MES.Application.Interfaces;
using MES.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MES.Infrastructure.Repositories;

public class Repository<TEntity>(AppDbContext dbContext) : IRepository<TEntity>
    where TEntity : AuditableEntity
{
    protected AppDbContext DbContext { get; } = dbContext;
    protected DbSet<TEntity> Entities => DbContext.Set<TEntity>();

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        await Entities.AsNoTracking()
            .OrderBy(entity => entity.Id)
            .Take(200)
            .ToListAsync(cancellationToken);

    public Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<TEntity> AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        entity.Id = Guid.NewGuid();
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        Entities.Add(entity);
        await DbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        var existing = await Entities.FindAsync([entity.Id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        var createdAt = existing.CreatedAt;
        DbContext.Entry(existing).CurrentValues.SetValues(entity);
        existing.CreatedAt = createdAt;
        existing.UpdatedAt = DateTime.UtcNow;
        await DbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await Entities.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        Entities.Remove(entity);
        await DbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
