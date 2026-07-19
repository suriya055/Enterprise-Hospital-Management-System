namespace Hospital.Domain.Authentication;

public sealed class LoginHistory
{
    private LoginHistory()
    {
    }

    public LoginHistory(Guid? userAccountId, string identifier, AuthenticationEventType eventType, bool succeeded, string ipAddress, string deviceName, DateTimeOffset occurredAt)
    {
        Id = Guid.NewGuid();
        UserAccountId = userAccountId;
        Identifier = identifier;
        EventType = eventType;
        Succeeded = succeeded;
        IpAddress = ipAddress;
        DeviceName = deviceName;
        OccurredAt = occurredAt;
    }

    public Guid Id { get; private set; }

    public Guid? UserAccountId { get; private set; }

    public string Identifier { get; private set; } = string.Empty;

    public AuthenticationEventType EventType { get; private set; }

    public bool Succeeded { get; private set; }

    public string IpAddress { get; private set; } = string.Empty;

    public string DeviceName { get; private set; } = string.Empty;

    public DateTimeOffset OccurredAt { get; private set; }

    public UserAccount? UserAccount { get; private set; }
}
