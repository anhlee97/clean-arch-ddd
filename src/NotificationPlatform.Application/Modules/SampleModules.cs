using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Domain.Entities;

namespace NotificationPlatform.Application.Modules;

public sealed record CreateServiceAccountCommand(string Name, string? Description) : ICommand<string>;
public sealed record GenerateApiKeyCommand(string ServiceAccountId, DateTimeOffset? ExpiresAt) : ICommand<string>;
public sealed record CreateProviderProfileCommand(string Code, string ProviderType, string ConfigJson) : ICommand<string>;
public sealed record CreateAttachmentProfileCommand(string Code, string ConfigJson) : ICommand<string>;
public sealed record CreateTemplateCommand(string Code, string SubjectTemplate, string BodyTemplate) : ICommand<string>;
public sealed record CreateNotificationConfigCommand(string Code, string Channel, string TemplateId, string ProviderProfileId, string? AttachmentProfileId, string RecipientPath) : ICommand<string>;
public sealed record RequeueMessageRecoveryCommand(string Id) : ICommand;
public sealed record GetMessageDetailQuery(string Id) : IQuery<Message?>;
public sealed record SearchMessageRecoveriesQuery(string? Status) : IQuery<IReadOnlyList<MessageRecovery>>;
