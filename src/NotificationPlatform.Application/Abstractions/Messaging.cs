using NotificationPlatform.Contracts;

namespace NotificationPlatform.Application.Abstractions;

public interface IMessagePublisher
{
    Task PublishAsync<TEvent>(string queueName, TEvent @event, CancellationToken cancellationToken) where TEvent : IIntegrationEvent;
}

public interface IMessageConsumer
{
    Task SubscribeAsync<TEvent>(string queueName, Func<TEvent, CancellationToken, Task> handler, CancellationToken cancellationToken) where TEvent : IIntegrationEvent;
}

public interface IMessageBus : IMessagePublisher, IMessageConsumer;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
}
