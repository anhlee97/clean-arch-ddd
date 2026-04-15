using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Contracts;
using NotificationPlatform.Domain.Entities;

namespace NotificationPlatform.Infrastructure.Workers;

public sealed class OutboxPublisherBackgroundService(IServiceScopeFactory scopeFactory, ILogger<OutboxPublisherBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = scopeFactory.CreateScope();
            var outbox = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
            var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var messages = await outbox.GetUnpublishedAsync(50, stoppingToken);
            foreach (var item in messages)
            {
                if (item.EventType == nameof(SendRequestAcceptedEvent))
                {
                    var e = JsonSerializer.Deserialize<SendRequestAcceptedEvent>(item.Payload);
                    if (e is not null)
                    {
                        await bus.PublishAsync("notification.dispatch", e, stoppingToken);
                        item.Published = true; item.PublishedAt = DateTimeOffset.UtcNow;
                        await outbox.UpdateAsync(item, stoppingToken);
                    }
                }
            }
            await uow.SaveChangesAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}

public sealed class DispatchConsumerBackgroundService(IMessageBus bus, ILogger<DispatchConsumerBackgroundService> logger) : RabbitMqConsumerBackgroundService<SendRequestAcceptedEvent>(bus, logger, "notification.dispatch")
{
    protected override Task HandleAsync(SendRequestAcceptedEvent @event, CancellationToken cancellationToken)
    {
        logger.LogInformation("Dispatch received for SendRequestId={SendRequestId}", @event.SendRequestId);
        return Task.CompletedTask;
    }
}

public sealed class RecoveryPollingBackgroundService(IServiceScopeFactory scopeFactory, ILogger<RecoveryPollingBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = scopeFactory.CreateScope();
            var recoveryRepo = scope.ServiceProvider.GetRequiredService<IRepository<MessageRecovery, string>>();
            var due = await recoveryRepo.ListAsync(x => x.CurrentStatus == "pending" && x.NextRetryAt <= DateTimeOffset.UtcNow, stoppingToken);
            foreach (var item in due)
            {
                item.RetryCount += 1;
                item.CurrentStatus = item.RetryCount >= item.MaxRetryCount ? "exhausted" : "pending";
                item.NextRetryAt = DateTimeOffset.UtcNow.AddMinutes(5);
                await recoveryRepo.UpdateAsync(item, stoppingToken);
            }
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(stoppingToken);
            logger.LogInformation("Recovery poll processed {Count} records", due.Count);
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }
}
