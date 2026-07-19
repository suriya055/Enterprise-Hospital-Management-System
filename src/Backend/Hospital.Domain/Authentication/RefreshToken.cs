namespace Hospital.Domain.Authentication;

public sealed class RefreshToken
{
    private RefreshToken()
    {
    }

    public RefreshToken(Guid userAccountId, Guid sessionId, string tokenHash, DateTimeOffset expiresAt, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        UserAccountId = userAccountId;
        AuthenticationSessionId = sessionId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid UserAccountId { get; private set; }

    public Guid AuthenticationSessionId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public string? RevocationReason { get; private set; }

    public Guid? ReplacedByTokenId { get; private set; }

    public UserAccount? UserAccount { get; private set; }

    public AuthenticationSession? AuthenticationSession { get; private set; }

    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;

    public void Revoke(DateTimeOffset now, string reason, Guid? replacedByTokenId = null)
    {
        RevokedAt = now;
        RevocationReason = reason;
        ReplacedByTokenId = replacedByTokenId;
    }
}
