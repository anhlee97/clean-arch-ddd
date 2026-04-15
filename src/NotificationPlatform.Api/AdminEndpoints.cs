using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Application.Modules;

namespace NotificationPlatform.Api;

public static class AdminEndpoints
{
    public static RouteGroupBuilder MapCrudPlaceholders(this RouteGroupBuilder group)
    {
        group.MapGet("/service-accounts", () => Results.Ok(Array.Empty<object>()));
        group.MapPost("/service-accounts", async (CreateServiceAccountCommand cmd, ICommandDispatcher d, CancellationToken ct) => Results.Ok(await d.DispatchAsync(cmd, ct)));
        group.MapGet("/api-keys", () => Results.Ok(Array.Empty<object>()));
        group.MapPost("/api-keys", async (GenerateApiKeyCommand cmd, ICommandDispatcher d, CancellationToken ct) => Results.Ok(await d.DispatchAsync(cmd, ct)));
        group.MapGet("/provider-profiles", () => Results.Ok(Array.Empty<object>()));
        group.MapPost("/provider-profiles", async (CreateProviderProfileCommand cmd, ICommandDispatcher d, CancellationToken ct) => Results.Ok(await d.DispatchAsync(cmd, ct)));
        group.MapGet("/attachment-profiles", () => Results.Ok(Array.Empty<object>()));
        group.MapPost("/attachment-profiles", async (CreateAttachmentProfileCommand cmd, ICommandDispatcher d, CancellationToken ct) => Results.Ok(await d.DispatchAsync(cmd, ct)));
        group.MapGet("/templates", () => Results.Ok(Array.Empty<object>()));
        group.MapPost("/templates", async (CreateTemplateCommand cmd, ICommandDispatcher d, CancellationToken ct) => Results.Ok(await d.DispatchAsync(cmd, ct)));
        group.MapGet("/notification-configs", () => Results.Ok(Array.Empty<object>()));
        group.MapPost("/notification-configs", async (CreateNotificationConfigCommand cmd, ICommandDispatcher d, CancellationToken ct) => Results.Ok(await d.DispatchAsync(cmd, ct)));
        group.MapGet("/send-requests", () => Results.Ok(Array.Empty<object>()));
        group.MapGet("/messages", () => Results.Ok(Array.Empty<object>()));
        group.MapGet("/delivery-attempts", () => Results.Ok(Array.Empty<object>()));
        group.MapGet("/message-recoveries", () => Results.Ok(Array.Empty<object>()));
        group.MapPost("/message-recoveries/{id}/requeue", async (string id, ICommandDispatcher d, CancellationToken ct) => { await d.DispatchAsync(new RequeueMessageRecoveryCommand(id), ct); return Results.Accepted(); });
        group.MapPost("/message-recoveries/{id}/discard", (string id) => Results.Accepted($"discarded:{id}"));
        return group;
    }
}
