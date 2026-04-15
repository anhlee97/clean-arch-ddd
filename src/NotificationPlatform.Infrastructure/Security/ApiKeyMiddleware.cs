using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NotificationPlatform.Infrastructure.Persistence;

namespace NotificationPlatform.Infrastructure.Security;

public sealed class ApiKeyAuthenticationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, NotificationDbContext dbContext, CancellationToken cancellationToken)
    {
        if (context.Request.Path.StartsWithSegments("/v1/admin")) { await next(context); return; }
        if (!context.Request.Headers.TryGetValue("X-Api-Key", out var key))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized; return;
        }

        var apiKey = await dbContext.ApiKeys.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.KeyHash == key.ToString(), cancellationToken);
        if (apiKey is null) { context.Response.StatusCode = StatusCodes.Status401Unauthorized; return; }

        var account = await dbContext.ServiceAccounts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == apiKey.ServiceAccountId, cancellationToken);
        context.Items["service_account_id"] = account?.Id;
        context.Items["service_account_name"] = account?.Name;
        await next(context);
    }
}
