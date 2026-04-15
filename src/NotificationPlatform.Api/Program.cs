using NotificationPlatform.Api;
using NotificationPlatform.Application;
using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Application.Modules.SendRequests;
using NotificationPlatform.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseApiKeyAuthentication();

app.MapPost("/v1/notification-configs/{code}/send", async (string code, SendNotificationRequest request, ICommandDispatcher dispatcher, CancellationToken ct) =>
{
    var id = await dispatcher.DispatchAsync(new SendNotificationCommand(code, request.IdempotencyKey, request.PayloadJson), ct);
    return Results.Accepted($"/v1/send-requests/{id}", new { requestId = id });
});

app.MapGet("/v1/send-requests/{id}", async (string id, IQueryDispatcher dispatcher, CancellationToken ct) =>
{
    var data = await dispatcher.DispatchAsync(new GetSendRequestDetailQuery(id), ct);
    return data is null ? Results.NotFound() : Results.Ok(data);
});

var admin = app.MapGroup("/v1/admin");
admin.MapCrudPlaceholders();

app.Run();

public sealed record SendNotificationRequest(string IdempotencyKey, string PayloadJson);
