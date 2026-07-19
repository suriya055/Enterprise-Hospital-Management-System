using Hospital.Domain.Authentication;

namespace Hospital.Application.Authentication.Abstractions;

public interface IAuthenticationRepository
{
    Task<UserAccount?> FindUserByIdentifierAsync(string identifier, CancellationToken cancellationToken);

    Task<UserAccount?> FindUserByIdAsync(Guid userAccountId, CancellationToken cancellationToken);

    Task<RefreshToken?> FindRefreshTokenAsync(string tokenHash, CancellationToken cancellationToken);

    Task<PasswordResetToken?> FindPasswordResetTokenAsync(string tokenHash, CancellationToken cancellationToken);

    Task<List<AuthenticationSession>> GetActiveSessionsAsync(Guid userAccountId, DateTimeOffset now, CancellationToken cancellationToken);

    void AddUser(UserAccount userAccount);

    void AddSession(AuthenticationSession session);

    void AddRefreshToken(RefreshToken refreshToken);

    void AddPasswordResetToken(PasswordResetToken passwordResetToken);

    void AddLoginHistory(LoginHistory loginHistory);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
