namespace Hospital.Desktop.Infrastructure.Authentication;

public interface IAuthenticationService
{
    bool IsAuthenticated { get; }

    UserSession? CurrentSession { get; }

    Task<bool> LoginAsync(string identifier, string password, bool rememberMe = false, CancellationToken cancellationToken = default);

    Task LogoutAsync(CancellationToken cancellationToken = default);
}
