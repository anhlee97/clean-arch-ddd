using Microsoft.Extensions.DependencyInjection;
using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Application.Modules;
using NotificationPlatform.Application.Modules.SendRequests;

namespace NotificationPlatform.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();
        services.AddScoped<IQueryDispatcher, QueryDispatcher>();

        services.AddScoped<ICommandHandler<SendNotificationCommand, string>, SendNotificationCommandHandler>();
        services.AddScoped<IQueryHandler<GetSendRequestDetailQuery, NotificationPlatform.Domain.Entities.SendRequest?>, GetSendRequestDetailQueryHandler>();
        services.AddScoped<IQueryHandler<SearchSendRequestsQuery, IReadOnlyList<NotificationPlatform.Domain.Entities.SendRequest>>, SearchSendRequestsQueryHandler>();

        services.AddScoped<ICommandHandler<CreateServiceAccountCommand, string>, CreateServiceAccountCommandHandler>();
        services.AddScoped<ICommandHandler<GenerateApiKeyCommand, string>, GenerateApiKeyCommandHandler>();
        services.AddScoped<ICommandHandler<CreateProviderProfileCommand, string>, CreateProviderProfileCommandHandler>();
        services.AddScoped<ICommandHandler<CreateAttachmentProfileCommand, string>, CreateAttachmentProfileCommandHandler>();
        services.AddScoped<ICommandHandler<CreateTemplateCommand, string>, CreateTemplateCommandHandler>();
        services.AddScoped<ICommandHandler<CreateNotificationConfigCommand, string>, CreateNotificationConfigCommandHandler>();
        services.AddScoped<ICommandHandler<RequeueMessageRecoveryCommand>, RequeueMessageRecoveryCommandHandler>();

        return services;
    }
}
