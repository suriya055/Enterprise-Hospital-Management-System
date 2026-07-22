namespace Hospital.Desktop.Infrastructure.Authentication;

public sealed class SessionManager : ISessionManager
{
    private readonly ITokenStore tokenStore;
    private UserSession? currentSession;

    public SessionManager(ITokenStore tokenStore)
    {
        this.tokenStore = tokenStore;
    }

    public event EventHandler<UserSession?>? SessionChanged;

    public UserSession? CurrentSession => currentSession;

    public bool IsAuthenticated => currentSession != null && tokenStore.IsAuthenticated;

    public void CreateSession(AuthClientResult authResult, string username, string role = "SUPER_ADMIN")
    {
        currentSession = new UserSession(
            authResult.UserAccountId,
            username,
            role,
            authResult.AccessToken,
            authResult.RefreshToken,
            Array.Empty<string>(),
            "Main General Hospital",
            "Clinical Services",
            Environment.MachineName,
            DateTime.UtcNow);

        tokenStore.Store(authResult);
        SessionChanged?.Invoke(this, currentSession);
    }

    public void TerminateSession()
    {
        currentSession = null;
        tokenStore.Clear();
        SessionChanged?.Invoke(this, null);
    }
}
