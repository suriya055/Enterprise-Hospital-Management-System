namespace Hospital.Domain.Authentication;

public sealed class AuthenticationSession
{
    private AuthenticationSession()
    {
    }

    public AuthenticationSession(Guid userAccountId, string deviceName, string ipAddress, DateTimeOffset expiresAt, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        UserAccountId = userAccountId;
        DeviceName = deviceName;
        IpAddress = ipAddress;
        CreatedAt = createdAt;
        LastSeenAt = createdAt;
        ExpiresAt = expiresAt;
    }

    public Guid Id { get; private set; }

    public Guid UserAccountId { get; private set; }

    public string DeviceName { get; private set; } = string.Empty;

    public string IpAddress { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset LastSeenAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public string? RevocationReason { get; private set; }

    public UserAccount? UserAccount { get; private set; }

    public List<RefreshToken> RefreshTokens { get; } = [];

    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;

    public void Touch(DateTimeOffset now)
    {
        LastSeenAt = now;
    }

    public void Revoke(DateTimeOffset now, string reason)
    {
        RevokedAt = now;
        RevocationReason = reason;
    }
}
