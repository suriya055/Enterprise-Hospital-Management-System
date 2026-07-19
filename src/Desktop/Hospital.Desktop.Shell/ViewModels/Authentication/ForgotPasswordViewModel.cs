using Hospital.Desktop.Infrastructure.Authentication;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authentication;

/// <summary>
/// ViewModel for the Forgot Password screen.
/// Sends a reset request and shows success/error feedback without revealing
/// whether the email/username exists (enumeration defence).
/// </summary>
public sealed class ForgotPasswordViewModel : ViewModelBase
{
    private readonly IAuthenticationApiClient authClient;
    private readonly INavigationService navigation;
    private readonly IBusyStateService busyState;

    private string emailOrUsername = string.Empty;
    private string errorMessage = string.Empty;
    private bool hasError;
    private bool isSubmitted;

    public ForgotPasswordViewModel(
        IAuthenticationApiClient authClient,
        INavigationService navigation,
        IBusyStateService busyState)
    {
        this.authClient = authClient;
        this.navigation = navigation;
        this.busyState = busyState;

        SubmitCommand = new AsyncRelayCommand(ExecuteSubmitAsync, CanSubmit);
        BackToLoginCommand = new RelayCommand(() => navigation.NavigateTo("Login"));
    }

    public string EmailOrUsername
    {
        get => emailOrUsername;
        set
        {
            if (SetProperty(ref emailOrUsername, value))
            {
                SubmitCommand.RaiseCanExecuteChanged();
                ClearError();
            }
        }
    }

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

    /// <summary>When true the success message panel is shown and input is hidden.</summary>
    public bool IsSubmitted
    {
        get => isSubmitted;
        private set => SetProperty(ref isSubmitted, value);
    }

    public AsyncRelayCommand SubmitCommand { get; }

    public RelayCommand BackToLoginCommand { get; }

    private bool CanSubmit() => !string.IsNullOrWhiteSpace(EmailOrUsername);

    private async Task ExecuteSubmitAsync(CancellationToken cancellationToken)
    {
        ClearError();
        using IDisposable busyHandle = busyState.Begin("Sending reset link…");
        try
        {
            await authClient.ForgotPasswordAsync(EmailOrUsername, cancellationToken);
            IsSubmitted = true;
        }
        catch (TaskCanceledException)
        {
            // Cancellation is expected — ignore
        }
#pragma warning disable CA1031
        catch (Exception)
        {
            SetError("Unable to reach the server. Please check your network connection.");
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
