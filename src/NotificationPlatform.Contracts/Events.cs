namespace NotificationPlatform.Contracts;

public interface IIntegrationEvent
{
    string EventId { get; }
    DateTimeOffset OccurredAt { get; }
}

public sealed record SendRequestAcceptedEvent(string EventId, DateTimeOffset OccurredAt, string SendRequestId, string NotificationConfigCode) : IIntegrationEvent;
public sealed record RecoveryMessageCommand(string EventId, DateTimeOffset OccurredAt, string MessageRecoveryId) : IIntegrationEvent;
