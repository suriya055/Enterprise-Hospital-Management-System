using Hospital.Application.Authentication.Abstractions;
using Hospital.Domain.Authentication;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Authentication;

public sealed class AuthenticationRepository(HospitalDbContext dbContext) : IAuthenticationRepository
{
    public Task<UserAccount?> FindUserByIdentifierAsync(string identifier, CancellationToken cancellationToken)
    {
        string normalized = identifier.Trim().ToLowerInvariant();
        return dbContext.UserAccounts
            .Include(x => x.Credential)
            .Include(x => x.Sessions).ThenInclude(x => x.RefreshTokens)
            .Include(x => x.RefreshTokens)
            .Include(x => x.PasswordResetTokens)
            .FirstOrDefaultAsync(x => x.Email == normalized || x.Username.ToLower() == normalized, cancellationToken);
    }

    public Task<UserAccount?> FindUserByIdAsync(Guid userAccountId, CancellationToken cancellationToken)
    {
        return dbContext.UserAccounts
            .Include(x => x.Credential)
            .Include(x => x.Sessions).ThenInclude(x => x.RefreshTokens)
            .Include(x => x.RefreshTokens)
            .Include(x => x.PasswordResetTokens)
            .FirstOrDefaultAsync(x => x.Id == userAccountId, cancellationToken);
    }

    public Task<RefreshToken?> FindRefreshTokenAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return dbContext.RefreshTokens
            .Include(x => x.UserAccount)
            .Include(x => x.AuthenticationSession)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);
    }

    public Task<PasswordResetToken?> FindPasswordResetTokenAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return dbContext.PasswordResetTokens
            .Include(x => x.UserAccount)!.ThenInclude(x => x!.Credential)
            .Include(x => x.UserAccount)!.ThenInclude(x => x!.Sessions).ThenInclude(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);
    }

    public Task<List<AuthenticationSession>> GetActiveSessionsAsync(Guid userAccountId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        return dbContext.AuthenticationSessions
            .Where(x => x.UserAccountId == userAccountId && x.RevokedAt == null && x.ExpiresAt > now)
            .OrderByDescending(x => x.LastSeenAt)
            .ToListAsync(cancellationToken);
    }

    public void AddUser(UserAccount userAccount) => dbContext.UserAccounts.Add(userAccount);

    public void AddSession(AuthenticationSession session) => dbContext.AuthenticationSessions.Add(session);

    public void AddRefreshToken(RefreshToken refreshToken) => dbContext.RefreshTokens.Add(refreshToken);

    public void AddPasswordResetToken(PasswordResetToken passwordResetToken) => dbContext.PasswordResetTokens.Add(passwordResetToken);

    public void AddLoginHistory(LoginHistory loginHistory) => dbContext.LoginHistory.Add(loginHistory);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => dbContext.SaveChangesAsync(cancellationToken);
}
