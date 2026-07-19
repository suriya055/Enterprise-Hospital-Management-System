namespace Hospital.Application.Authentication.Models;

public sealed record AuthTokenResult(
    Guid UserAccountId,
    Guid SessionId,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);
