using System.Text.Json;
using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Contracts;
using NotificationPlatform.Domain.Entities;

namespace NotificationPlatform.Application.Modules.SendRequests;

public sealed record SendNotificationCommand(string NotificationConfigCode, string IdempotencyKey, string PayloadJson) : ICommand<string>;
public sealed record GetSendRequestDetailQuery(string Id) : IQuery<SendRequest?>;
public sealed record SearchSendRequestsQuery(string? ConfigCode) : IQuery<IReadOnlyList<SendRequest>>;

public sealed class SendNotificationCommandHandler(
    IRepository<SendRequest, string> sendRequestRepository,
    IRepository<NotificationConfig, string> configRepository,
    IOutboxRepository outboxRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<SendNotificationCommand, string>
{
    public async Task<string> HandleAsync(SendNotificationCommand command, CancellationToken cancellationToken)
    {
        if (await sendRequestRepository.ExistsAsync(x => x.IdempotencyKey == command.IdempotencyKey, cancellationToken))
            throw new InvalidOperationException("Duplicate idempotency key.");

        var config = (await configRepository.ListAsync(x => x.Code == command.NotificationConfigCode, cancellationToken)).FirstOrDefault()
            ?? throw new InvalidOperationException("Notification config not found.");

        var request = new SendRequest
        {
            Id = Guid.NewGuid().ToString(),
            NotificationConfigId = config.Id,
            IdempotencyKey = command.IdempotencyKey,
            PayloadJson = command.PayloadJson
        };

        var integrationEvent = new SendRequestAcceptedEvent(Guid.NewGuid().ToString(), DateTimeOffset.UtcNow, request.Id, command.NotificationConfigCode);
        var outbox = new OutboxMessage
        {
            Id = Guid.NewGuid().ToString(),
            EventType = nameof(SendRequestAcceptedEvent),
            Payload = JsonSerializer.Serialize(integrationEvent)
        };

        await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await sendRequestRepository.AddAsync(request, ct);
            await outboxRepository.AddAsync(outbox, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, cancellationToken);

        return request.Id;
    }
}

public sealed class GetSendRequestDetailQueryHandler(IRepository<SendRequest, string> repository) : IQueryHandler<GetSendRequestDetailQuery, SendRequest?>
{
    public Task<SendRequest?> HandleAsync(GetSendRequestDetailQuery query, CancellationToken cancellationToken)
        => repository.FindAsync(query.Id, cancellationToken);
}

public sealed class SearchSendRequestsQueryHandler(IRepository<SendRequest, string> repository) : IQueryHandler<SearchSendRequestsQuery, IReadOnlyList<SendRequest>>
{
    public Task<IReadOnlyList<SendRequest>> HandleAsync(SearchSendRequestsQuery query, CancellationToken cancellationToken)
        => repository.ListAsync(query.ConfigCode is null ? null : x => x.NotificationConfigId == query.ConfigCode, cancellationToken);
}
