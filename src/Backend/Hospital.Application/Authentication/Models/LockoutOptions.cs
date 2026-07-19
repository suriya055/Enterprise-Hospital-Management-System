namespace Hospital.Application.Authentication.Models;

public sealed class LockoutOptions
{
    public int FailedLoginThreshold { get; init; } = 5;

    public int LockDurationMinutes { get; init; } = 15;
}
