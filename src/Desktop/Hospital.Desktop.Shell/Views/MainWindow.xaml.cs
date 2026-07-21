using System.Windows;
using System.Windows.Controls;
using Hospital.Desktop.Shared.Services;
using Hospital.Desktop.Shell.ViewModels.Authentication;
using Hospital.Desktop.Shell.ViewModels.MasterData;
using Hospital.Desktop.Shell.ViewModels.Operations;
using Hospital.Desktop.Shell.ViewModels.Reporting;
using Hospital.Desktop.Shell.Views.Authentication;
using Hospital.Desktop.Shell.Views.MasterData;
using Hospital.Desktop.Shell.Views.Operations;
using Hospital.Desktop.Shell.Views.Reporting;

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
        SessionExpiredViewModel sessionExpiredViewModel,
        ReportingWorkspaceViewModel reportingWorkspaceViewModel,
        MasterDataDashboardViewModel masterDataDashboardViewModel,
        OperationsWorkspaceViewModel operationsWorkspaceViewModel)
    {
        InitializeComponent();

        views = new Dictionary<string, UserControl>(StringComparer.OrdinalIgnoreCase)
        {
            ["Login"] = new LoginView { DataContext = loginViewModel },
            ["ForgotPassword"] = new ForgotPasswordView { DataContext = forgotPasswordViewModel },
            ["ResetPassword"] = new ResetPasswordView { DataContext = resetPasswordViewModel },
            ["ChangePassword"] = new ChangePasswordView { DataContext = changePasswordViewModel },
            ["SessionExpired"] = new SessionExpiredView { DataContext = sessionExpiredViewModel },
            ["Dashboard"] = new ReportingWorkspaceView { DataContext = reportingWorkspaceViewModel },
            ["Reporting"] = new ReportingWorkspaceView { DataContext = reportingWorkspaceViewModel },
            ["MasterData"] = new MasterDataDashboardView { DataContext = masterDataDashboardViewModel },
            ["Operations"] = new OperationsWorkspaceView { DataContext = operationsWorkspaceViewModel },
        };

        navigationService.Navigated += (_, _) =>
        {
            string location = navigationService.CurrentLocation;
            ShowView(location);
            if (string.Equals(location, "Dashboard", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(location, "Reporting", StringComparison.OrdinalIgnoreCase))
            {
                reportingWorkspaceViewModel.RefreshCommand.Execute(null);
            }
            else if (string.Equals(location, "MasterData", StringComparison.OrdinalIgnoreCase))
            {
                masterDataDashboardViewModel.LoadDashboardCommand.Execute(null);
            }
        };

        ShowView(navigationService.CurrentLocation);
    }

    public ContentControl CurrentContentHost => ContentHost;

    private void ShowView(string location)
    {
        bool found = views.TryGetValue(location, out UserControl? view);
        UserControl targetView = found ? view! : views["Login"];
        Serilog.Log.Information("[WPF-MainWindow] ShowView('{Location}') resolved UserControl type {ViewType} (Found={Found})", location, targetView.GetType().Name, found);
        ContentHost.Content = targetView;
    }
}
