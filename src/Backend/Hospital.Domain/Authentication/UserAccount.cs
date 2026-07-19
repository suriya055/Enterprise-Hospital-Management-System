namespace Hospital.Domain.Authentication;

public sealed class UserAccount
{
    private UserAccount()
    {
    }

    public UserAccount(string email, string username, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        Email = email.Trim().ToLowerInvariant();
        Username = username.Trim();
        IsActive = true;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string Username { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public int FailedLoginCount { get; private set; }

    public DateTimeOffset? LockedUntil { get; private set; }

    public DateTimeOffset? LastLoginAt { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public UserCredential? Credential { get; private set; }

    public List<AuthenticationSession> Sessions { get; } = [];

    public List<RefreshToken> RefreshTokens { get; } = [];

    public List<PasswordResetToken> PasswordResetTokens { get; } = [];

    public List<LoginHistory> LoginHistory { get; } = [];

    public bool IsLocked(DateTimeOffset now) => LockedUntil is not null && LockedUntil > now;

    public void AttachCredential(UserCredential credential, DateTimeOffset now)
    {
        Credential = credential;
        UpdatedAt = now;
    }

    public void RecordSuccessfulLogin(DateTimeOffset now)
    {
        FailedLoginCount = 0;
        LockedUntil = null;
        LastLoginAt = now;
        UpdatedAt = now;
    }

    public bool RecordFailedLogin(int threshold, TimeSpan lockDuration, DateTimeOffset now)
    {
        FailedLoginCount++;
        UpdatedAt = now;

        if (FailedLoginCount < threshold)
        {
            return false;
        }

        LockedUntil = now.Add(lockDuration);
        return true;
    }

    public void Unlock(DateTimeOffset now)
    {
        FailedLoginCount = 0;
        LockedUntil = null;
        UpdatedAt = now;
    }
}
