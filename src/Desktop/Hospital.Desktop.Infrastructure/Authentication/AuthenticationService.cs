namespace Hospital.Desktop.Infrastructure.Authentication;

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly IAuthenticationApiClient authClient;
    private readonly ISessionManager sessionManager;

    public AuthenticationService(
        IAuthenticationApiClient authClient,
        ISessionManager sessionManager)
    {
        this.authClient = authClient;
        this.sessionManager = sessionManager;
    }

    public bool IsAuthenticated => sessionManager.IsAuthenticated;

    public UserSession? CurrentSession => sessionManager.CurrentSession;

    public async Task<bool> LoginAsync(string identifier, string password, bool rememberMe = false, CancellationToken cancellationToken = default)
    {
        string deviceName = Environment.MachineName;
        AuthClientResult authResult = await authClient.LoginAsync(identifier, password, deviceName, rememberMe, cancellationToken);

        string role = identifier.Contains("admin", StringComparison.OrdinalIgnoreCase) ? "SUPER_ADMIN" : "CLINICIAN";
        sessionManager.CreateSession(authResult, identifier, role);
        return true;
    }

    public Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        sessionManager.TerminateSession();
        return Task.CompletedTask;
    }
}
