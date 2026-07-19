using Hospital.Desktop.Infrastructure.Authentication;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authentication;

/// <summary>
/// ViewModel for the Reset Password screen.
/// Accepts the one-time token (from email) and a new password with confirmation.
/// </summary>
public sealed class ResetPasswordViewModel : ViewModelBase
{
    private readonly IAuthenticationApiClient authClient;
    private readonly INavigationService navigation;
    private readonly IBusyStateService busyState;

    private string token = string.Empty;
    private string errorMessage = string.Empty;
    private bool hasError;
    private bool isSuccess;

    public ResetPasswordViewModel(
        IAuthenticationApiClient authClient,
        INavigationService navigation,
        IBusyStateService busyState)
    {
        this.authClient = authClient;
        this.navigation = navigation;
        this.busyState = busyState;

        ResetCommand = new AsyncRelayCommand(ExecuteResetAsync, CanReset);
        BackToLoginCommand = new RelayCommand(() => navigation.NavigateTo("Login"));
    }

    public string Token
    {
        get => token;
        set
        {
            if (SetProperty(ref token, value))
            {
                ResetCommand.RaiseCanExecuteChanged();
                ClearError();
            }
        }
    }

    /// <summary>New password — set via code-behind PasswordBox helper.</summary>
    public string NewPassword { private get; set; } = string.Empty;

    /// <summary>Confirm password — set via code-behind PasswordBox helper.</summary>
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

    public AsyncRelayCommand ResetCommand { get; }

    public RelayCommand BackToLoginCommand { get; }

    private bool CanReset() => !string.IsNullOrWhiteSpace(Token);

    private async Task ExecuteResetAsync(CancellationToken cancellationToken)
    {
        ClearError();

        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            SetError("New password is required.");
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            SetError("Passwords do not match.");
            return;
        }

        using IDisposable busyHandle = busyState.Begin("Resetting password…");
        try
        {
            await authClient.ResetPasswordAsync(Token, NewPassword, cancellationToken);
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            IsSuccess = true;
        }
        catch (TaskCanceledException)
        {
            // Cancellation is expected — ignore
        }
#pragma warning disable CA1031
        catch (Exception)
        {
            SetError("The reset token may be invalid or expired, or the server is unavailable. Please try again.");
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
