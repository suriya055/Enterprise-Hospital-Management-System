namespace Hospital.Desktop.Infrastructure.Authentication;

public interface ISessionManager
{
    event EventHandler<UserSession?>? SessionChanged;

    UserSession? CurrentSession { get; }

    bool IsAuthenticated { get; }

    void CreateSession(AuthClientResult authResult, string username, string role = "SUPER_ADMIN");

    void TerminateSession();
}
