namespace Hospital.Domain.Authentication;

public sealed class UserCredential
{
    private UserCredential()
    {
    }

    public UserCredential(Guid userAccountId, string passwordHash, DateTimeOffset changedAt)
    {
        Id = Guid.NewGuid();
        UserAccountId = userAccountId;
        PasswordHash = passwordHash;
        PasswordChangedAt = changedAt;
    }

    public Guid Id { get; private set; }

    public Guid UserAccountId { get; private set; }

    public string PasswordHash { get; private set; } = string.Empty;

    public DateTimeOffset PasswordChangedAt { get; private set; }

    public UserAccount? UserAccount { get; private set; }

    public void ChangePassword(string passwordHash, DateTimeOffset changedAt)
    {
        PasswordHash = passwordHash;
        PasswordChangedAt = changedAt;
    }
}
