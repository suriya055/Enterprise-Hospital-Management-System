namespace Hospital.Domain.Authentication;

public enum AuthenticationEventType
{
    SuccessfulLogin = 1,
    FailedLogin = 2,
    Logout = 3,
    PasswordChange = 4,
    PasswordResetRequested = 5,
    PasswordResetCompleted = 6,
    AccountLocked = 7,
    AccountUnlocked = 8,
    TokenRefresh = 9,
    SessionRevoked = 10,
}
