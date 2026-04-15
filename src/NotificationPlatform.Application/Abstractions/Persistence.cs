using System.Linq.Expressions;
using NotificationPlatform.Domain.Common;

namespace NotificationPlatform.Application.Abstractions;

public interface IReadOnlyRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>
{
    IQueryable<TEntity> Queryable(bool ignoreSoftDelete = false);
    Task<TEntity> GetAsync(TKey id, CancellationToken cancellationToken);
    Task<TEntity?> FindAsync(TKey id, CancellationToken cancellationToken, bool ignoreSoftDelete = false);
    Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate, CancellationToken cancellationToken, bool ignoreSoftDelete = false);
    Task<long> CountAsync(Expression<Func<TEntity, bool>>? predicate, CancellationToken cancellationToken, bool ignoreSoftDelete = false);
    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken, bool ignoreSoftDelete = false);
}

public interface IRepository<TEntity, TKey> : IReadOnlyRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>
{
    Task AddAsync(TEntity entity, CancellationToken cancellationToken);
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken);
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken);
    Task SoftDeleteAsync(TEntity entity, CancellationToken cancellationToken);
}

public interface IOutboxRepository : IRepository<NotificationPlatform.Domain.Entities.OutboxMessage, string>
{
    Task<IReadOnlyList<NotificationPlatform.Domain.Entities.OutboxMessage>> GetUnpublishedAsync(int take, CancellationToken cancellationToken);
}

public interface IUnitOfWork
{
    Task BeginTransactionAsync(CancellationToken cancellationToken);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    Task CommitAsync(CancellationToken cancellationToken);
    Task RollbackAsync(CancellationToken cancellationToken);
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken);
}
