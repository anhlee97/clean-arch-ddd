namespace NotificationPlatform.Domain.Common;

public interface IEntity<TKey>
{
    TKey Id { get; }
}

public abstract class Entity<TKey> : IEntity<TKey>
{
    public TKey Id { get; set; } = default!;
}

public abstract class AggregateRoot<TKey> : Entity<TKey>;

public interface ISoftDelete
{
    bool IsDeleted { get; set; }
    DateTimeOffset? DeletedAt { get; set; }
}

public interface IHasCreationTime { DateTimeOffset CreationTime { get; set; } }
public interface IHasCreator { string? CreatorId { get; set; } }
public interface IHasModificationTime { DateTimeOffset? LastModificationTime { get; set; } }
public interface IHasModifier { string? LastModifierId { get; set; } }

public interface ICreationAuditedObject : IHasCreationTime, IHasCreator;
public interface IModificationAuditedObject : IHasModificationTime, IHasModifier;
public interface IAuditedObject : ICreationAuditedObject, IModificationAuditedObject;

public interface IHasConcurrencyStamp { string ConcurrencyStamp { get; set; } }

public abstract class AuditedEntity<TKey> : AggregateRoot<TKey>, IAuditedObject
{
    public DateTimeOffset CreationTime { get; set; }
    public string? CreatorId { get; set; }
    public DateTimeOffset? LastModificationTime { get; set; }
    public string? LastModifierId { get; set; }
}

public abstract class FullAuditedEntity<TKey> : AuditedEntity<TKey>, ISoftDelete
{
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
