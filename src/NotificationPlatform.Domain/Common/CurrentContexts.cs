namespace NotificationPlatform.Domain.Common;

public interface ICurrentUser
{
    string? Id { get; }
    string? UserName { get; }
    bool IsAuthenticated { get; }
}

public interface ICurrentServiceAccount
{
    string? Id { get; }
    string? Name { get; }
    bool IsAuthenticated { get; }
}
