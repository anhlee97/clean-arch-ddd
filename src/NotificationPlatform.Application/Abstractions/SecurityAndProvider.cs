namespace NotificationPlatform.Application.Abstractions;

public interface IApiKeyHasher { string Hash(string plainText); bool Verify(string plainText, string hash); }
public interface ISecretProtector { string Protect(string plainText); string Unprotect(string cipherText); }

public sealed record SendNotificationProviderRequest(string Recipient, string Subject, string Body, string ProviderConfigJson);
public sealed record SendNotificationProviderResult(bool Success, string Response, bool IsTemporaryFailure, string? ExternalId = null);

public interface INotificationProvider
{
    string ProviderType { get; }
    Task<SendNotificationProviderResult> SendAsync(SendNotificationProviderRequest request, CancellationToken cancellationToken);
}

public interface INotificationProviderFactory
{
    INotificationProvider Resolve(string providerType);
}

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken);
    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken);
}
