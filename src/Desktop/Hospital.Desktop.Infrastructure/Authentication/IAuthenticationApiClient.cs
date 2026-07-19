namespace Hospital.Desktop.Infrastructure.Authentication;

public interface IAuthenticationApiClient
{
    Task<AuthClientResult> LoginAsync(string identifier, string password, string deviceName, bool rememberMe, CancellationToken cancellationToken);

    Task<AuthClientResult> RefreshAsync(string refreshToken, string deviceName, CancellationToken cancellationToken);

    Task LogoutAsync(Guid sessionId, string refreshToken, CancellationToken cancellationToken);

    Task ForgotPasswordAsync(string emailOrUsername, CancellationToken cancellationToken);

    Task ResetPasswordAsync(string token, string newPassword, CancellationToken cancellationToken);

    Task ChangePasswordAsync(string accessToken, string currentPassword, string newPassword, CancellationToken cancellationToken);
}
