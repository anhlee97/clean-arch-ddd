using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Domain.Common;
using NotificationPlatform.Domain.Entities;

namespace NotificationPlatform.Infrastructure.Persistence;

public class EfCoreRepository<TEntity, TKey>(NotificationDbContext dbContext) : IRepository<TEntity, TKey>
    where TEntity : class, IEntity<TKey>
{
    protected readonly NotificationDbContext DbContext = dbContext;
    protected readonly DbSet<TEntity> DbSet = dbContext.Set<TEntity>();

    public IQueryable<TEntity> Queryable(bool ignoreSoftDelete = false)
    {
        var query = DbSet.AsQueryable();
        if (ignoreSoftDelete) query = query.IgnoreQueryFilters();
        return query;
    }

    public async Task<TEntity> GetAsync(TKey id, CancellationToken cancellationToken)
        => await FindAsync(id, cancellationToken) ?? throw new KeyNotFoundException($"{typeof(TEntity).Name}({id}) not found.");

    public Task<TEntity?> FindAsync(TKey id, CancellationToken cancellationToken, bool ignoreSoftDelete = false)
        => Queryable(ignoreSoftDelete).FirstOrDefaultAsync(x => EqualityComparer<TKey>.Default.Equals(x.Id, id), cancellationToken);

    public async Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate, CancellationToken cancellationToken, bool ignoreSoftDelete = false)
    {
        var query = Queryable(ignoreSoftDelete);
        if (predicate is not null) query = query.Where(predicate);
        return await query.ToListAsync(cancellationToken);
    }

    public Task AddAsync(TEntity entity, CancellationToken cancellationToken) => DbSet.AddAsync(entity, cancellationToken).AsTask();
    public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken) { DbSet.Update(entity); return Task.CompletedTask; }
    public Task DeleteAsync(TEntity entity, CancellationToken cancellationToken) { DbSet.Remove(entity); return Task.CompletedTask; }

    public Task SoftDeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        if (entity is ISoftDelete softDelete) { softDelete.IsDeleted = true; softDelete.DeletedAt = DateTimeOffset.UtcNow; DbSet.Update(entity);} else DbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<long> CountAsync(Expression<Func<TEntity, bool>>? predicate, CancellationToken cancellationToken, bool ignoreSoftDelete = false)
    {
        var query = Queryable(ignoreSoftDelete);
        if (predicate is not null) query = query.Where(predicate);
        return query.LongCountAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken, bool ignoreSoftDelete = false)
        => Queryable(ignoreSoftDelete).AnyAsync(predicate, cancellationToken);
}

public sealed class OutboxRepository(NotificationDbContext dbContext) : EfCoreRepository<OutboxMessage, string>(dbContext), IOutboxRepository
{
    public async Task<IReadOnlyList<OutboxMessage>> GetUnpublishedAsync(int take, CancellationToken cancellationToken)
        => await DbSet.Where(x => !x.Published).OrderBy(x => x.CreationTime).Take(take).ToListAsync(cancellationToken);
}
