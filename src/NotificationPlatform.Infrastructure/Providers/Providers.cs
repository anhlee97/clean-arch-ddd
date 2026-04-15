using Microsoft.Extensions.DependencyInjection;
using NotificationPlatform.Application.Abstractions;

namespace NotificationPlatform.Infrastructure.Providers;

public sealed class MockEmailProvider : INotificationProvider
{
    public string ProviderType => "mock_email";
    public Task<SendNotificationProviderResult> SendAsync(SendNotificationProviderRequest request, CancellationToken cancellationToken)
        => Task.FromResult(new SendNotificationProviderResult(true, "mock_email_sent", false, Guid.NewGuid().ToString()));
}

public sealed class MockTelegramProvider : INotificationProvider
{
    public string ProviderType => "mock_telegram";
    public Task<SendNotificationProviderResult> SendAsync(SendNotificationProviderRequest request, CancellationToken cancellationToken)
        => Task.FromResult(new SendNotificationProviderResult(true, "mock_telegram_sent", false, Guid.NewGuid().ToString()));
}

public sealed class MockGoogleChatProvider : INotificationProvider
{
    public string ProviderType => "mock_googlechat";
    public Task<SendNotificationProviderResult> SendAsync(SendNotificationProviderRequest request, CancellationToken cancellationToken)
        => Task.FromResult(new SendNotificationProviderResult(true, "mock_googlechat_sent", false, Guid.NewGuid().ToString()));
}

public sealed class NotificationProviderFactory(IEnumerable<INotificationProvider> providers) : INotificationProviderFactory
{
    public INotificationProvider Resolve(string providerType)
        => providers.FirstOrDefault(x => x.ProviderType.Equals(providerType, StringComparison.OrdinalIgnoreCase))
           ?? throw new InvalidOperationException($"Provider {providerType} is not registered.");
}

public sealed class InMemoryCacheService : ICacheService
{
    private readonly Dictionary<string, (object Value, DateTimeOffset ExpireAt)> _cache = [];
    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(key, out var value) && value.ExpireAt > DateTimeOffset.UtcNow) return Task.FromResult((T?)value.Value);
        return Task.FromResult(default(T));
    }
    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken)
    {
        _cache[key] = (value!, DateTimeOffset.UtcNow.Add(ttl));
        return Task.CompletedTask;
    }
}
