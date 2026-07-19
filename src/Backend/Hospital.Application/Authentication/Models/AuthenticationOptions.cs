namespace Hospital.Application.Authentication.Models;

public sealed class AuthenticationOptions
{
    public const string SectionName = "Authentication";

    public PasswordPolicyOptions PasswordPolicy { get; init; } = new();

    public LockoutOptions Lockout { get; init; } = new();

    public JwtOptions Jwt { get; init; } = new();

    public SessionOptions Sessions { get; init; } = new();
}
