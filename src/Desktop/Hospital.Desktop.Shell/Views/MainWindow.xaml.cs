using System.Windows;
using System.Windows.Controls;
using Hospital.Desktop.Shared.Services;
using Hospital.Desktop.Shell.ViewModels.Authentication;
using Hospital.Desktop.Shell.Views.Authentication;

namespace Hospital.Desktop.Shell.Views;

public partial class MainWindow : Window
{
    private readonly IReadOnlyDictionary<string, UserControl> views;

    public MainWindow(
        INavigationService navigationService,
        LoginViewModel loginViewModel,
        ForgotPasswordViewModel forgotPasswordViewModel,
        ResetPasswordViewModel resetPasswordViewModel,
        ChangePasswordViewModel changePasswordViewModel,
        SessionExpiredViewModel sessionExpiredViewModel)
    {
        InitializeComponent();

        views = new Dictionary<string, UserControl>(StringComparer.OrdinalIgnoreCase)
        {
            ["Login"] = new LoginView { DataContext = loginViewModel },
            ["ForgotPassword"] = new ForgotPasswordView { DataContext = forgotPasswordViewModel },
            ["ResetPassword"] = new ResetPasswordView { DataContext = resetPasswordViewModel },
            ["ChangePassword"] = new ChangePasswordView { DataContext = changePasswordViewModel },
            ["SessionExpired"] = new SessionExpiredView { DataContext = sessionExpiredViewModel },
        };

        navigationService.Navigated += (_, _) => ShowView(navigationService.CurrentLocation);
        ShowView(navigationService.CurrentLocation);
    }

    private void ShowView(string location)
    {
        ContentHost.Content = views.TryGetValue(location, out UserControl? view)
            ? view
            : views["Login"];
    }
}
