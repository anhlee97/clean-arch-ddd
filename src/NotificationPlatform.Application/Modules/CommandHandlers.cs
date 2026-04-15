using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Domain.Entities;

namespace NotificationPlatform.Application.Modules;

public sealed class CreateServiceAccountCommandHandler(IRepository<ServiceAccount, string> repository, IUnitOfWork uow) : ICommandHandler<CreateServiceAccountCommand, string>
{
    public async Task<string> HandleAsync(CreateServiceAccountCommand command, CancellationToken cancellationToken)
    {
        var entity = new ServiceAccount { Id = Guid.NewGuid().ToString(), Name = command.Name, Description = command.Description };
        await repository.AddAsync(entity, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}

public sealed class GenerateApiKeyCommandHandler(IRepository<ApiKey, string> repository, IUnitOfWork uow, IApiKeyHasher hasher) : ICommandHandler<GenerateApiKeyCommand, string>
{
    public async Task<string> HandleAsync(GenerateApiKeyCommand command, CancellationToken cancellationToken)
    {
        var rawKey = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var entity = new ApiKey { Id = Guid.NewGuid().ToString(), ServiceAccountId = command.ServiceAccountId, KeyHash = hasher.Hash(rawKey), ExpiresAt = command.ExpiresAt };
        await repository.AddAsync(entity, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return rawKey;
    }
}

public sealed class CreateProviderProfileCommandHandler(IRepository<ProviderProfile, string> repository, IUnitOfWork uow) : ICommandHandler<CreateProviderProfileCommand, string>
{
    public async Task<string> HandleAsync(CreateProviderProfileCommand command, CancellationToken cancellationToken)
    {
        var entity = new ProviderProfile { Id = Guid.NewGuid().ToString(), Code = command.Code, ProviderType = command.ProviderType, ConfigJson = command.ConfigJson };
        await repository.AddAsync(entity, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}

public sealed class CreateAttachmentProfileCommandHandler(IRepository<AttachmentProfile, string> repository, IUnitOfWork uow) : ICommandHandler<CreateAttachmentProfileCommand, string>
{
    public async Task<string> HandleAsync(CreateAttachmentProfileCommand command, CancellationToken cancellationToken)
    {
        var entity = new AttachmentProfile { Id = Guid.NewGuid().ToString(), Code = command.Code, ConfigJson = command.ConfigJson };
        await repository.AddAsync(entity, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}

public sealed class CreateTemplateCommandHandler(IRepository<Template, string> repository, IUnitOfWork uow) : ICommandHandler<CreateTemplateCommand, string>
{
    public async Task<string> HandleAsync(CreateTemplateCommand command, CancellationToken cancellationToken)
    {
        var entity = new Template { Id = Guid.NewGuid().ToString(), Code = command.Code, SubjectTemplate = command.SubjectTemplate, BodyTemplate = command.BodyTemplate };
        await repository.AddAsync(entity, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}

public sealed class CreateNotificationConfigCommandHandler(IRepository<NotificationConfig, string> repository, IUnitOfWork uow) : ICommandHandler<CreateNotificationConfigCommand, string>
{
    public async Task<string> HandleAsync(CreateNotificationConfigCommand command, CancellationToken cancellationToken)
    {
        var entity = new NotificationConfig { Id = Guid.NewGuid().ToString(), Code = command.Code, Channel = command.Channel, TemplateId = command.TemplateId, ProviderProfileId = command.ProviderProfileId, AttachmentProfileId = command.AttachmentProfileId, RecipientPath = command.RecipientPath };
        await repository.AddAsync(entity, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}

public sealed class RequeueMessageRecoveryCommandHandler(IRepository<MessageRecovery, string> repository, IUnitOfWork uow) : ICommandHandler<RequeueMessageRecoveryCommand>
{
    public async Task HandleAsync(RequeueMessageRecoveryCommand command, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsync(command.Id, cancellationToken);
        entity.CurrentStatus = "pending";
        entity.NextRetryAt = DateTimeOffset.UtcNow;
        await repository.UpdateAsync(entity, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
    }
}
