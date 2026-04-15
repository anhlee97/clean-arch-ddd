using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Domain.Common;
using NotificationPlatform.Domain.Entities;
using NotificationPlatform.Infrastructure.Messaging;
using NotificationPlatform.Infrastructure.Persistence;
using NotificationPlatform.Infrastructure.Providers;
using NotificationPlatform.Infrastructure.Security;
using NotificationPlatform.Infrastructure.Workers;

namespace NotificationPlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, bool forWorker = false)
    {
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.AddDbContext<NotificationDbContext>(opt =>
            opt.UseOracle(configuration.GetConnectionString("Oracle") ?? "User Id=noti;Password=noti;Data Source=localhost:1521/XEPDB1"));

        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped(typeof(IRepository<,>), typeof(EfCoreRepository<,>));
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<IMessageBus, RabbitMqPublisher>();
        services.AddScoped<IMessagePublisher>(sp => sp.GetRequiredService<IMessageBus>());

        services.AddSingleton<IApiKeyHasher, Sha256ApiKeyHasher>();
        services.AddSingleton<ISecretProtector, AesSecretProtector>();
        services.AddSingleton<ICacheService, InMemoryCacheService>();

        services.AddScoped<INotificationProviderFactory, NotificationProviderFactory>();
        services.AddScoped<INotificationProvider, MockEmailProvider>();
        services.AddScoped<INotificationProvider, MockTelegramProvider>();
        services.AddScoped<INotificationProvider, MockGoogleChatProvider>();

        if (forWorker)
        {
            services.AddScoped<ICurrentUser, WorkerCurrentUser>();
            services.AddScoped<ICurrentServiceAccount, WorkerCurrentServiceAccount>();
            services.AddHostedService<OutboxPublisherBackgroundService>();
            services.AddHostedService<DispatchConsumerBackgroundService>();
            services.AddHostedService<RecoveryPollingBackgroundService>();
        }
        else
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, HttpCurrentUser>();
            services.AddScoped<ICurrentServiceAccount, HttpCurrentServiceAccount>();
        }

        return services;
    }

    public static IApplicationBuilder UseApiKeyAuthentication(this IApplicationBuilder app)
        => app.UseMiddleware<ApiKeyAuthenticationMiddleware>();
}
