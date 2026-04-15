using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationPlatform.Domain.Entities;

namespace NotificationPlatform.Infrastructure.Persistence;

public sealed class UserConfig : IEntityTypeConfiguration<User> { public void Configure(EntityTypeBuilder<User> b){ b.ToTable("NOTI_USERS"); EntityTypeConfigHelper.ConfigureBase(b); b.Property(x=>x.UserName).HasMaxLength(200).IsRequired(); }}
public sealed class ServiceAccountConfig : IEntityTypeConfiguration<ServiceAccount> { public void Configure(EntityTypeBuilder<ServiceAccount> b){ b.ToTable("NOTI_SERVICE_ACCOUNTS"); EntityTypeConfigHelper.ConfigureBase(b); b.Property(x=>x.Name).HasMaxLength(200).IsRequired(); }}
public sealed class ApiKeyConfig : IEntityTypeConfiguration<ApiKey> { public void Configure(EntityTypeBuilder<ApiKey> b){ b.ToTable("NOTI_API_KEYS"); EntityTypeConfigHelper.ConfigureBase(b); b.Property(x=>x.KeyHash).HasColumnType("CLOB"); b.Property(x=>x.ServiceAccountId).HasColumnType("VARCHAR2(36)"); }}
public sealed class ProviderProfileConfig : IEntityTypeConfiguration<ProviderProfile> { public void Configure(EntityTypeBuilder<ProviderProfile> b){ b.ToTable("NOTI_PROVIDER_PROFILES"); EntityTypeConfigHelper.ConfigureBase(b); b.Property(x=>x.ConfigJson).HasColumnType("CLOB"); }}
public sealed class AttachmentProfileConfig : IEntityTypeConfiguration<AttachmentProfile> { public void Configure(EntityTypeBuilder<AttachmentProfile> b){ b.ToTable("NOTI_ATTACHMENT_PROFILES"); EntityTypeConfigHelper.ConfigureBase(b); b.Property(x=>x.ConfigJson).HasColumnType("CLOB"); }}
public sealed class TemplateConfig : IEntityTypeConfiguration<Template> { public void Configure(EntityTypeBuilder<Template> b){ b.ToTable("NOTI_TEMPLATES"); EntityTypeConfigHelper.ConfigureBase(b); b.Property(x=>x.BodyTemplate).HasColumnType("CLOB"); }}
public sealed class NotificationConfigConfig : IEntityTypeConfiguration<NotificationConfig> { public void Configure(EntityTypeBuilder<NotificationConfig> b){ b.ToTable("NOTI_NOTIFICATION_CONFIGS"); EntityTypeConfigHelper.ConfigureBase(b); }}
public sealed class SendRequestConfig : IEntityTypeConfiguration<SendRequest> { public void Configure(EntityTypeBuilder<SendRequest> b){ b.ToTable("NOTI_SEND_REQUESTS"); EntityTypeConfigHelper.ConfigureBase(b); b.Property(x=>x.PayloadJson).HasColumnType("CLOB"); }}
public sealed class MessageConfig : IEntityTypeConfiguration<Message> { public void Configure(EntityTypeBuilder<Message> b){ b.ToTable("NOTI_MESSAGES"); EntityTypeConfigHelper.ConfigureBase(b); b.Property(x=>x.Body).HasColumnType("CLOB"); }}
public sealed class DeliveryAttemptConfig : IEntityTypeConfiguration<DeliveryAttempt> { public void Configure(EntityTypeBuilder<DeliveryAttempt> b){ b.ToTable("NOTI_DELIVERY_ATTEMPTS"); EntityTypeConfigHelper.ConfigureAudit(b); b.Property(x=>x.ProviderResponse).HasColumnType("CLOB"); }}
public sealed class MessageRecoveryConfig : IEntityTypeConfiguration<MessageRecovery> { public void Configure(EntityTypeBuilder<MessageRecovery> b){ b.ToTable("NOTI_MESSAGE_RECOVERIES"); EntityTypeConfigHelper.ConfigureBase(b); }}
public sealed class AuditLogConfig : IEntityTypeConfiguration<AuditLog> { public void Configure(EntityTypeBuilder<AuditLog> b){ b.ToTable("NOTI_AUDIT_LOGS"); EntityTypeConfigHelper.ConfigureAudit(b); b.Property(x=>x.Data).HasColumnType("CLOB"); }}
public sealed class OutboxMessageConfig : IEntityTypeConfiguration<OutboxMessage> { public void Configure(EntityTypeBuilder<OutboxMessage> b){ b.ToTable("NOTI_OUTBOX_MESSAGES"); EntityTypeConfigHelper.ConfigureAudit(b); b.Property(x=>x.Payload).HasColumnType("CLOB"); }}

internal static class EntityTypeConfigHelper
{
    public static void ConfigureBase<T>(EntityTypeBuilder<T> b) where T : NotificationPlatform.Domain.Common.FullAuditedEntity<string>
    {
        EntityTypeConfigHelper.ConfigureAudit(b);
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnType("VARCHAR2(36)");
        b.Property(x => x.ConcurrencyStamp).HasMaxLength(64);
        b.Property(x => x.CreationTime).HasColumnType("TIMESTAMP");
        b.Property(x => x.LastModificationTime).HasColumnType("TIMESTAMP");
        b.Property(x => x.DeletedAt).HasColumnType("TIMESTAMP");
    }

    public static void ConfigureAudit<T>(EntityTypeBuilder<T> b) where T : NotificationPlatform.Domain.Common.AuditedEntity<string>
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnType("VARCHAR2(36)");
        b.Property(x => x.CreationTime).HasColumnType("TIMESTAMP");
        b.Property(x => x.LastModificationTime).HasColumnType("TIMESTAMP");
    }
}
