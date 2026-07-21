namespace Hospital.Desktop.Infrastructure.Authentication;

/// <summary>
/// Thread-safe in-memory token store. Stores authentication state for the current session.
/// Does not persist to disk — tokens are lost on application restart, requiring re-login.
/// </summary>
public sealed class TokenStore : ITokenStore
{
    private readonly object syncLock = new();
    private string? accessToken;
    private string? refreshToken;
    private Guid sessionId;
    private Guid userAccountId;
    private DateTimeOffset accessTokenExpiresAt;

    /// <inheritdoc/>
    public event EventHandler? AuthenticationStateChanged;

    /// <inheritdoc/>
    public string? AccessToken
    {
        get
        {
            lock (syncLock)
            {
                return accessToken;
            }
        }
    }

    /// <inheritdoc/>
    public string? RefreshToken
    {
        get
        {
            lock (syncLock)
            {
                return refreshToken;
            }
        }
    }

    /// <inheritdoc/>
    public Guid SessionId
    {
        get
        {
            lock (syncLock)
            {
                return sessionId;
            }
        }
    }

    /// <inheritdoc/>
    public Guid UserAccountId
    {
        get
        {
            lock (syncLock)
            {
                return userAccountId;
            }
        }
    }

    /// <inheritdoc/>
    public DateTimeOffset AccessTokenExpiresAt
    {
        get
        {
            lock (syncLock)
            {
                return accessTokenExpiresAt;
            }
        }
    }

    /// <inheritdoc/>
    public bool IsAuthenticated
    {
        get
        {
            lock (syncLock)
            {
                return accessToken is not null
                    && refreshToken is not null
                    && sessionId != Guid.Empty;
            }
        }
    }

    /// <inheritdoc/>
    public void Store(AuthClientResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        lock (syncLock)
        {
            accessToken = result.AccessToken;
            refreshToken = result.RefreshToken;
            sessionId = result.SessionId;
            userAccountId = result.UserAccountId;
            accessTokenExpiresAt = result.AccessTokenExpiresAt;
        }

        Serilog.Log.Information("[WPF-TokenStore] Access & Refresh Tokens stored successfully for UserAccountId {UserAccountId}, SessionId {SessionId}", userAccountId, sessionId);
        AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc/>
    public void Clear()
    {
        lock (syncLock)
        {
            accessToken = null;
            refreshToken = null;
            sessionId = Guid.Empty;
            userAccountId = Guid.Empty;
            accessTokenExpiresAt = DateTimeOffset.MinValue;
        }

        AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
    }
}
