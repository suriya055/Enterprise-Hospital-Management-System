using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Hospital.Application.Authentication.Abstractions;
using Hospital.Application.Authentication.Models;
using Hospital.Contracts.Time;
using Hospital.Domain.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Hospital.Infrastructure.Authentication;

public sealed class JwtTokenService(IOptions<AuthenticationOptions> options, IClock clock) : IJwtTokenService
{
    public AuthTokenResult CreateTokenResult(UserAccount userAccount, AuthenticationSession session, string refreshToken, DateTimeOffset refreshTokenExpiresAt)
    {
        JwtOptions jwt = options.Value.Jwt;
        DateTimeOffset expiresAt = clock.UtcNow.AddMinutes(jwt.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userAccount.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, userAccount.Email),
            new("username", userAccount.Username),
            new("sid", session.Id.ToString()),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, clock.UtcNow.UtcDateTime, expiresAt.UtcDateTime, credentials);

        return new AuthTokenResult(
            userAccount.Id,
            session.Id,
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt,
            refreshToken,
            refreshTokenExpiresAt);
    }
}
