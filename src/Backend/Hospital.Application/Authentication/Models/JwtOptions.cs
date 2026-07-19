namespace Hospital.Application.Authentication.Models;

public sealed class JwtOptions
{
    public string Issuer { get; init; } = "EnterpriseHospital";

    public string Audience { get; init; } = "EnterpriseHospital.Desktop";

    public string SigningKey { get; init; } = "development-only-signing-key-change-in-production-32";

    public int AccessTokenMinutes { get; init; } = 15;
}
