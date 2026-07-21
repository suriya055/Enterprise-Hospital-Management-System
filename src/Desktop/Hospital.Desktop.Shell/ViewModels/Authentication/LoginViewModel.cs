using Hospital.Desktop.Infrastructure.Authentication;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authentication;

/// <summary>
/// ViewModel for the Login screen.
/// </summary>
public sealed class LoginViewModel : ViewModelBase
{
    private readonly IAuthenticationApiClient authClient;
    private readonly ITokenStore tokenStore;
    private readonly INavigationService navigation;
    private readonly IBusyStateService busyState;

    private string identifier = string.Empty;
    private string password = string.Empty;
    private string errorMessage = string.Empty;
    private bool hasError;
    private bool rememberMe;

    public LoginViewModel(
        IAuthenticationApiClient authClient,
        ITokenStore tokenStore,
        INavigationService navigation,
        IBusyStateService busyState)
    {
        this.authClient = authClient;
        this.tokenStore = tokenStore;
        this.navigation = navigation;
        this.busyState = busyState;

        LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync, CanLogin);
        NavigateToForgotPasswordCommand = new RelayCommand(() => navigation.NavigateTo("ForgotPassword"));
    }

    public string Identifier
    {
        get => identifier;
        set
        {
            if (SetProperty(ref identifier, value))
            {
                LoginCommand.RaiseCanExecuteChanged();
                ClearError();
            }
        }
    }

    public string Password
    {
        get => password;
        set
        {
            if (SetProperty(ref password, value))
            {
                LoginCommand.RaiseCanExecuteChanged();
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

    public bool RememberMe
    {
        get => rememberMe;
        set => SetProperty(ref rememberMe, value);
    }

    public AsyncRelayCommand LoginCommand { get; }

    public RelayCommand NavigateToForgotPasswordCommand { get; }

    private bool CanLogin() =>
        !string.IsNullOrWhiteSpace(Identifier) &&
        !string.IsNullOrWhiteSpace(Password);

    private async Task ExecuteLoginAsync(CancellationToken cancellationToken)
    {
        ClearError();
        using IDisposable busyHandle = busyState.Begin("Signing in…");
        try
        {
            Serilog.Log.Information("[WPF-UI] ExecuteLoginAsync initiated for identifier {Identifier}", identifier);
            string deviceName = Environment.MachineName;
            AuthClientResult result = await authClient.LoginAsync(
                identifier,
                password,
                deviceName,
                rememberMe,
                cancellationToken);

            Serilog.Log.Information("[WPF-UI] Authentication succeeded for UserAccountId {UserAccountId}. Storing token and navigating to Dashboard...", result.UserAccountId);
            tokenStore.Store(result);
            Password = string.Empty;
            navigation.NavigateTo("Dashboard");
        }
        catch (TaskCanceledException)
        {
            // Cancellation is expected — ignore
        }
#pragma warning disable CA1031
        catch (Exception ex)
        {
            string message = ex.Message.Contains("401", StringComparison.Ordinal) ||
                             ex.Message.Contains("Unauthorized", StringComparison.OrdinalIgnoreCase) ||
                             ex.Message.Contains("Invalid username", StringComparison.OrdinalIgnoreCase) ||
                             ex.Message.Contains("Invalid credentials", StringComparison.OrdinalIgnoreCase)
                ? "Invalid username or password."
                : ex.Message.Contains("connect", StringComparison.OrdinalIgnoreCase) ||
                  ex.Message.Contains("refused", StringComparison.OrdinalIgnoreCase) ||
                  ex.Message.Contains("HttpRequestException", StringComparison.OrdinalIgnoreCase) ||
                  ex.Message.Contains("No connection", StringComparison.OrdinalIgnoreCase)
                    ? "Unable to reach the server. Please check your network connection and ensure backend API is running."
                    : !string.IsNullOrWhiteSpace(ex.Message) && !ex.Message.StartsWith("Response status code", StringComparison.OrdinalIgnoreCase)
                        ? ex.Message
                        : "An unexpected error occurred. Please try again.";

            SetError(message);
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
