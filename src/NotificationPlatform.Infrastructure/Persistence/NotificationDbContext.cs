using Microsoft.EntityFrameworkCore;
using NotificationPlatform.Domain.Common;
using NotificationPlatform.Domain.Entities;

namespace NotificationPlatform.Infrastructure.Persistence;

public sealed class NotificationDbContext(
    DbContextOptions<NotificationDbContext> options,
    ICurrentUser currentUser,
    ICurrentServiceAccount currentServiceAccount) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ServiceAccount> ServiceAccounts => Set<ServiceAccount>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<ProviderProfile> ProviderProfiles => Set<ProviderProfile>();
    public DbSet<AttachmentProfile> AttachmentProfiles => Set<AttachmentProfile>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<NotificationConfig> NotificationConfigs => Set<NotificationConfig>();
    public DbSet<SendRequest> SendRequests => Set<SendRequest>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<DeliveryAttempt> DeliveryAttempts => Set<DeliveryAttempt>();
    public DbSet<MessageRecovery> MessageRecoveries => Set<MessageRecovery>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationDbContext).Assembly);
        foreach (var entity in modelBuilder.Model.GetEntityTypes().Where(e => typeof(ISoftDelete).IsAssignableFrom(e.ClrType)))
        {
            var method = typeof(NotificationDbContext).GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.MakeGenericMethod(entity.ClrType);
            method.Invoke(null, [modelBuilder]);
        }
    }

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder builder) where TEntity : class, ISoftDelete
        => builder.Entity<TEntity>().HasQueryFilter(x => !x.IsDeleted);

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var actor = currentUser.Id ?? currentServiceAccount.Id;
        var now = DateTimeOffset.UtcNow;
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is ICreationAuditedObject created && entry.State == EntityState.Added)
            {
                created.CreationTime = now;
                created.CreatorId = actor;
            }
            if (entry.Entity is IModificationAuditedObject modified && (entry.State == EntityState.Modified || entry.State == EntityState.Added))
            {
                modified.LastModificationTime = now;
                modified.LastModifierId = actor;
            }
            if (entry.Entity is ISoftDelete softDelete && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                softDelete.IsDeleted = true;
                softDelete.DeletedAt = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
