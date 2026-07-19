namespace Hospital.Application.Authentication.Models;

public sealed class SessionOptions
{
    public int SessionTimeoutMinutes { get; init; } = 480;

    public int RememberMeDays { get; init; } = 30;

    public int RefreshTokenDays { get; init; } = 7;

    public int PasswordResetTokenMinutes { get; init; } = 30;
}
