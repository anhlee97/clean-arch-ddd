using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using NotificationPlatform.Application.Abstractions;
using NotificationPlatform.Domain.Common;

namespace NotificationPlatform.Infrastructure.Security;

public sealed class Sha256ApiKeyHasher : IApiKeyHasher
{
    public string Hash(string plainText) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(plainText)));
    public bool Verify(string plainText, string hash) => Hash(plainText) == hash;
}

public sealed class AesSecretProtector : ISecretProtector
{
    public string Protect(string plainText) => Convert.ToBase64String(Encoding.UTF8.GetBytes($"enc::{plainText}"));
    public string Unprotect(string cipherText) => Encoding.UTF8.GetString(Convert.FromBase64String(cipherText)).Replace("enc::", string.Empty);
}

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? Id => accessor.HttpContext?.User.FindFirst("sub")?.Value;
    public string? UserName => accessor.HttpContext?.User.Identity?.Name;
    public bool IsAuthenticated => accessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}

public sealed class HttpCurrentServiceAccount(IHttpContextAccessor accessor) : ICurrentServiceAccount
{
    public string? Id => accessor.HttpContext?.Items["service_account_id"] as string;
    public string? Name => accessor.HttpContext?.Items["service_account_name"] as string;
    public bool IsAuthenticated => Id is not null;
}

public sealed class WorkerCurrentUser : ICurrentUser { public string? Id => "system-worker"; public string? UserName => "system-worker"; public bool IsAuthenticated => true; }
public sealed class WorkerCurrentServiceAccount : ICurrentServiceAccount { public string? Id => "system-service"; public string? Name => "system-service"; public bool IsAuthenticated => true; }
