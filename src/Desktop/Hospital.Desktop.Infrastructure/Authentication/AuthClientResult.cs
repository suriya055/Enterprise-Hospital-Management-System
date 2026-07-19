namespace Hospital.Desktop.Infrastructure.Authentication;

public sealed record AuthClientResult(
    Guid UserAccountId,
    Guid SessionId,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);
