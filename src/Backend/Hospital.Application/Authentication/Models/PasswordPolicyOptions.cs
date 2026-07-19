namespace Hospital.Application.Authentication.Models;

public sealed class PasswordPolicyOptions
{
    public int MinimumLength { get; init; } = 12;

    public bool RequireUppercase { get; init; } = true;

    public bool RequireLowercase { get; init; } = true;

    public bool RequireNumber { get; init; } = true;

    public bool RequireSpecialCharacter { get; init; } = true;
}
