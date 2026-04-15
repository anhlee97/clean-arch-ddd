using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Contracts;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NotificationPlatform.Infrastructure.Messaging;

public sealed class RabbitMqPublisher(IOptions<RabbitMqOptions> options) : IMessageBus
{
    private readonly RabbitMqOptions _options = options.Value;

    private IConnection CreateConnection()
    {
        var factory = new ConnectionFactory { HostName = _options.HostName, Port = _options.Port, UserName = _options.UserName, Password = _options.Password };
        return factory.CreateConnection();
    }

    public Task PublishAsync<TEvent>(string queueName, TEvent @event, CancellationToken cancellationToken) where TEvent : IIntegrationEvent
    {
        using var connection = CreateConnection();
        using var channel = connection.CreateModel();
        channel.QueueDeclare(queueName, true, false, false);
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event));
        channel.BasicPublish("", queueName, null, body);
        return Task.CompletedTask;
    }

    public Task SubscribeAsync<TEvent>(string queueName, Func<TEvent, CancellationToken, Task> handler, CancellationToken cancellationToken) where TEvent : IIntegrationEvent
    {
        using var connection = CreateConnection();
        using var channel = connection.CreateModel();
        channel.QueueDeclare(queueName, true, false, false);
        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (_, args) =>
        {
            var payload = Encoding.UTF8.GetString(args.Body.ToArray());
            var @event = JsonSerializer.Deserialize<TEvent>(payload);
            if (@event is not null) await handler(@event, cancellationToken);
            channel.BasicAck(args.DeliveryTag, false);
        };
        channel.BasicConsume(queueName, false, consumer);
        return Task.CompletedTask;
    }
}

public abstract class RabbitMqConsumerBackgroundService<TEvent>(
    IMessageBus messageBus,
    ILogger logger,
    string queueName) : BackgroundService where TEvent : IIntegrationEvent
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Subscribing queue {QueueName}", queueName);
        return messageBus.SubscribeAsync<TEvent>(queueName, HandleAsync, stoppingToken);
    }

    protected abstract Task HandleAsync(TEvent @event, CancellationToken cancellationToken);
}
