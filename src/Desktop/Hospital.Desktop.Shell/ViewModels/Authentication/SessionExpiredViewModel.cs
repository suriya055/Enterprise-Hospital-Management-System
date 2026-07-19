using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authentication;

/// <summary>
/// ViewModel for the Session Expired screen.
/// Displayed when the server returns 401 after session timeout.
/// </summary>
public sealed class SessionExpiredViewModel : ViewModelBase
{
    private readonly INavigationService navigation;

    public SessionExpiredViewModel(INavigationService navigation)
    {
        this.navigation = navigation;
        ReturnToLoginCommand = new RelayCommand(() => navigation.NavigateTo("Login"));
    }

    public string Message => "Your session has expired. For security purposes you have been signed out. Please sign in again to continue.";

    public RelayCommand ReturnToLoginCommand { get; }
}
