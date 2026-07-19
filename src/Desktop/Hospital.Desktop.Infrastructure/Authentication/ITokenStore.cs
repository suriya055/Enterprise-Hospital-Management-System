namespace Hospital.Desktop.Infrastructure.Authentication;

/// <summary>
/// Represents the in-memory authenticated session state for the desktop application.
/// Stores tokens and their expiry for proactive refresh.
/// </summary>
public interface ITokenStore
{
    /// <summary>Raised when authentication state changes.</summary>
    event EventHandler? AuthenticationStateChanged;

    /// <summary>Gets the current JWT access token, or null if not authenticated.</summary>
    string? AccessToken { get; }

    /// <summary>Gets the current refresh token, or null if not authenticated.</summary>
    string? RefreshToken { get; }

    /// <summary>Gets the current session identifier, or Guid.Empty if not authenticated.</summary>
    Guid SessionId { get; }

    /// <summary>Gets the authenticated user account identifier.</summary>
    Guid UserAccountId { get; }

    /// <summary>Gets the expiry of the access token.</summary>
    DateTimeOffset AccessTokenExpiresAt { get; }

    /// <summary>Gets a value indicating whether the user is currently authenticated.</summary>
    bool IsAuthenticated { get; }

    /// <summary>Stores authentication tokens after a successful login or token refresh.</summary>
    void Store(AuthClientResult result);

    /// <summary>Clears all token state (logout).</summary>
    void Clear();
}
