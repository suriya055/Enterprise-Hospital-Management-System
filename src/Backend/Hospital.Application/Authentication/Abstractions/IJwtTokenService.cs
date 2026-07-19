using Hospital.Application.Authentication.Models;
using Hospital.Domain.Authentication;

namespace Hospital.Application.Authentication.Abstractions;

public interface IJwtTokenService
{
    AuthTokenResult CreateTokenResult(UserAccount userAccount, AuthenticationSession session, string refreshToken, DateTimeOffset refreshTokenExpiresAt);
}
