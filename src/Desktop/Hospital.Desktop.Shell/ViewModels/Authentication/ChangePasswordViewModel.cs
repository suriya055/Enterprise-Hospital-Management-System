using Hospital.Desktop.Infrastructure.Authentication;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authentication;

/// <summary>
/// ViewModel for the Change Password screen (authenticated users).
/// Verifies current password and sets a new password with confirmation.
/// </summary>
public sealed class ChangePasswordViewModel : ViewModelBase
{
    private readonly IAuthenticationApiClient authClient;
    private readonly ITokenStore tokenStore;
    private readonly IBusyStateService busyState;

    private string errorMessage = string.Empty;
    private bool hasError;
    private bool isSuccess;

    public ChangePasswordViewModel(
        IAuthenticationApiClient authClient,
        ITokenStore tokenStore,
        IBusyStateService busyState)
    {
        this.authClient = authClient;
        this.tokenStore = tokenStore;
        this.busyState = busyState;

        ChangeCommand = new AsyncRelayCommand(ExecuteChangeAsync);
    }

    /// <summary>Current password — set via code-behind PasswordBox helper.</summary>
    public string CurrentPassword { private get; set; } = string.Empty;

    /// <summary>New password — set via code-behind PasswordBox helper.</summary>
    public string NewPassword { private get; set; } = string.Empty;

    /// <summary>Confirm new password — set via code-behind PasswordBox helper.</summary>
    public string ConfirmPassword { private get; set; } = string.Empty;

    public string ErrorMessage
    {
        get => errorMessage;
        private set => SetProperty(ref errorMessage, value);
    }

    public bool HasError
    {
        get => hasError;
        private set => SetProperty(ref hasError, value);
    }

    public bool IsSuccess
    {
        get => isSuccess;
        private set => SetProperty(ref isSuccess, value);
    }

    public AsyncRelayCommand ChangeCommand { get; }

    private async Task ExecuteChangeAsync(CancellationToken cancellationToken)
    {
        ClearError();

        if (string.IsNullOrWhiteSpace(CurrentPassword))
        {
            SetError("Current password is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            SetError("New password is required.");
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            SetError("New passwords do not match.");
            return;
        }

        if (!tokenStore.IsAuthenticated)
        {
            SetError("You must be signed in to change your password.");
            return;
        }

        using IDisposable busyHandle = busyState.Begin("Changing password…");
        try
        {
            await authClient.ChangePasswordAsync(
                tokenStore.AccessToken!,
                CurrentPassword,
                NewPassword,
                cancellationToken);

            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            tokenStore.Clear();
            IsSuccess = true;
        }
        catch (TaskCanceledException)
        {
            // Cancellation is expected — ignore
        }
#pragma warning disable CA1031
        catch (Exception)
        {
            SetError("The operation failed. Your current password may be incorrect, or the server is unavailable.");
        }
#pragma warning restore CA1031
    }

    private void SetError(string message)
    {
        ErrorMessage = message;
        HasError = true;
    }

    private void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }
}
