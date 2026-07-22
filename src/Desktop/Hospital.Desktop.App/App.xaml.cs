using System.Windows;
using Hospital.Desktop.App.Windows;
using Hospital.Desktop.Infrastructure;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;
using Hospital.Desktop.Shell.ViewModels;
using Hospital.Desktop.Shell.ViewModels.Appointment;
using Hospital.Desktop.Shell.ViewModels.Authentication;
using Hospital.Desktop.Shell.ViewModels.Authorization;
using Hospital.Desktop.Shell.ViewModels.Billing;
using Hospital.Desktop.Shell.ViewModels.Doctor;
using Hospital.Desktop.Shell.ViewModels.EMR;
using Hospital.Desktop.Shell.ViewModels.Employee;
using Hospital.Desktop.Shell.ViewModels.Inventory;
using Hospital.Desktop.Shell.ViewModels.Laboratory;
using Hospital.Desktop.Shell.ViewModels.MasterData;
using Hospital.Desktop.Shell.ViewModels.Notification;
using Hospital.Desktop.Shell.ViewModels.Operations;
using Hospital.Desktop.Shell.ViewModels.Patient;
using Hospital.Desktop.Shell.ViewModels.Pharmacy;
using Hospital.Desktop.Shell.ViewModels.Reporting;
using Hospital.Desktop.Shell.Views;
using Hospital.Desktop.Shell.Views.Appointment;
using Hospital.Desktop.Shell.Views.Authentication;
using Hospital.Desktop.Shell.Views.Authorization;
using Hospital.Desktop.Shell.Views.Billing;
using Hospital.Desktop.Shell.Views.Doctor;
using Hospital.Desktop.Shell.Views.EMR;
using Hospital.Desktop.Shell.Views.Employee;
using Hospital.Desktop.Shell.Views.Inventory;
using Hospital.Desktop.Shell.Views.Laboratory;
using Hospital.Desktop.Shell.Views.MasterData;
using Hospital.Desktop.Shell.Views.Notification;
using Hospital.Desktop.Shell.Views.Operations;
using Hospital.Desktop.Shell.Views.Patient;
using Hospital.Desktop.Shell.Views.Pharmacy;
using Hospital.Desktop.Shell.Views.Reporting;
using Hospital.Observability.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace Hospital.Desktop.App;

public partial class App : System.Windows.Application
{
    private IHost? host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure Explicit Shutdown Mode so intermediate window closes do not exit the application
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        Log.Logger = SerilogBootstrapper.CreateBootstrapLogger();
        DispatcherUnhandledException += HandleDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += HandleDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += HandleTaskUnhandledException;

        Log.Information("[App] Application starting up...");
        var splash = new SplashWindow();
        splash.Show();

        try
        {
            host = Host.CreateDefaultBuilder(e.Args)
                .ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);
                    configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                    configuration.AddJsonFile(
                        $"appsettings.{context.HostingEnvironment.EnvironmentName}.json",
                        optional: true,
                        reloadOnChange: true);
                })
                .UseSerilog((context, services, configuration) =>
                {
                    configuration
                        .ReadFrom.Configuration(context.Configuration)
                        .ReadFrom.Services(services)
                        .Enrich.FromLogContext()
                        .WriteTo.File("logs/desktop-.log", rollingInterval: RollingInterval.Day);
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddDesktopInfrastructure(context.Configuration);

                    // Application Windows
                    services.AddTransient<SplashWindow>();
                    services.AddTransient<LoginWindow>();
                    services.AddTransient<MainWindow>();

                    // Shell components
                    services.AddTransient<ShellViewModel>();
                    services.AddTransient<ShellView>();

                    // Authentication ViewModels & Views
                    services.AddTransient<LoginViewModel>();
                    services.AddTransient<LoginView>();
                    services.AddTransient<ForgotPasswordViewModel>();
                    services.AddTransient<ForgotPasswordView>();
                    services.AddTransient<ResetPasswordViewModel>();
                    services.AddTransient<ResetPasswordView>();
                    services.AddTransient<ChangePasswordViewModel>();
                    services.AddTransient<ChangePasswordView>();
                    services.AddTransient<SessionExpiredViewModel>();
                    services.AddTransient<SessionExpiredView>();

                    // Workspace ViewModels & Views
                    services.AddTransient<ReportingWorkspaceViewModel>();
                    services.AddTransient<ReportingWorkspaceView>();
                    services.AddTransient<PatientListViewModel>();
                    services.AddTransient<PatientListView>();
                    services.AddTransient<DoctorListViewModel>();
                    services.AddTransient<DoctorListView>();
                    services.AddTransient<AppointmentCalendarViewModel>();
                    services.AddTransient<AppointmentCalendarView>();
                    services.AddTransient<ConsultationWorkspaceViewModel>();
                    services.AddTransient<ConsultationWorkspaceView>();
                    services.AddTransient<BillingWorkspaceViewModel>();
                    services.AddTransient<BillingWorkspaceView>();
                    services.AddTransient<PharmacyWorkspaceViewModel>();
                    services.AddTransient<PharmacyWorkspaceView>();
                    services.AddTransient<LabWorkspaceViewModel>();
                    services.AddTransient<LabWorkspaceView>();
                    services.AddTransient<InventoryWorkspaceViewModel>();
                    services.AddTransient<InventoryWorkspaceView>();
                    services.AddTransient<EmployeeListViewModel>();
                    services.AddTransient<EmployeeListView>();
                    services.AddTransient<MasterDataDashboardViewModel>();
                    services.AddTransient<MasterDataDashboardView>();
                    services.AddTransient<OperationsWorkspaceViewModel>();
                    services.AddTransient<OperationsWorkspaceView>();
                    services.AddTransient<RoleListViewModel>();
                    services.AddTransient<RoleManagementView>();
                    services.AddTransient<NotificationWorkspaceViewModel>();
                    services.AddTransient<NotificationWorkspaceView>();
                })
                .Build();

            await host.StartAsync();

            // Populate Module Registry
            var registry = host.Services.GetRequiredService<IModuleRegistry>();
            RegisterModules(registry);

            Log.Information("[App] Host started successfully. Closing splash and showing LoginWindow...");
            splash.Close();
            ShowLoginExperience();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "[App] Fatal exception during application startup.");
            MessageBox.Show($"Startup Error: {ex.Message}\n\n{ex}", "Fatal Startup Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    private void ShowLoginExperience()
    {
        if (host == null)
        {
            return;
        }

        try
        {
            Log.Information("[App] Resolving LoginViewModel and displaying LoginWindow...");
            var loginViewModel = host.Services.GetRequiredService<LoginViewModel>();
            var loginWindow = new LoginWindow(loginViewModel);

            loginViewModel.LoginSucceeded += (s, args) =>
            {
                Log.Information("[App] Login succeeded handler triggered. Opening Enterprise Shell...");
                OpenEnterpriseShell();

                Log.Information("[App] Closing LoginWindow...");
                loginWindow.Close();
            };

            loginWindow.Show();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "[App] Exception in ShowLoginExperience.");
            MessageBox.Show($"Login Experience Error: {ex.Message}\n\n{ex}", "Login Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenEnterpriseShell()
    {
        if (host == null)
        {
            return;
        }

        try
        {
            Log.Information("[App] Resolving ShellViewModel & ShellView from DI...");
            var shellViewModel = host.Services.GetRequiredService<ShellViewModel>();
            var shellView = host.Services.GetRequiredService<ShellView>();

            Log.Information("[App] Constructing MainWindow with ShellView & ShellViewModel...");
            var mainWindow = new MainWindow(shellView, shellViewModel);

            shellViewModel.LogoutRequested += (s, args) =>
            {
                Log.Information("[App] Logout requested. Closing MainWindow and displaying LoginWindow...");
                mainWindow.Close();
                ShowLoginExperience();
            };

            Log.Information("[App] Showing MainWindow and assigning Application.Current.MainWindow...");
            mainWindow.Show();
            MainWindow = mainWindow;

            var navigation = host.Services.GetRequiredService<INavigationService>();
            navigation.NavigateTo(WorkspaceId.Dashboard);
            Log.Information("[App] Enterprise Shell successfully initialized and Dashboard displayed.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "[App] Exception while initializing Enterprise Shell.");
            MessageBox.Show($"Enterprise Shell Error: {ex.Message}\n\n{ex}", "Shell Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static void RegisterModules(IModuleRegistry registry)
    {
        // Primary Enterprise Healthcare Modules (Organized by Enterprise Information Architecture)
        registry.Register(new ModuleDefinition(WorkspaceId.Dashboard, "Dashboard", "Executive KPI Dashboard", "🏠", "Dashboard", new[] { PermissionId.PatientRead.ToString() }, typeof(ReportingWorkspaceViewModel), typeof(ReportingWorkspaceView), 1));
        registry.Register(new ModuleDefinition(WorkspaceId.Patients, "Patient Management", "Patients & Registrations", "👥", "Clinical Care", new[] { PermissionId.PatientRead.ToString() }, typeof(PatientListViewModel), typeof(PatientListView), 2));
        registry.Register(new ModuleDefinition(WorkspaceId.Appointments, "Appointments", "Scheduling & Calendar", "📅", "Clinical Care", new[] { PermissionId.AppointmentRead.ToString() }, typeof(AppointmentCalendarViewModel), typeof(AppointmentCalendarView), 3));
        registry.Register(new ModuleDefinition(WorkspaceId.Emr, "EMR / Consultations", "Electronic Medical Records", "📋", "Clinical Care", new[] { PermissionId.EmrRead.ToString() }, typeof(ConsultationWorkspaceViewModel), typeof(ConsultationWorkspaceView), 4));
        registry.Register(new ModuleDefinition(WorkspaceId.Doctors, "Providers", "Physicians & Clinical Staff", "👨‍⚕️", "Clinical Care", new[] { PermissionId.DoctorRead.ToString() }, typeof(DoctorListViewModel), typeof(DoctorListView), 5));
        registry.Register(new ModuleDefinition(WorkspaceId.Laboratory, "Laboratory", "Lab Diagnostics & Results", "🧪", "Diagnostics", new[] { PermissionId.LaboratoryRead.ToString() }, typeof(LabWorkspaceViewModel), typeof(LabWorkspaceView), 6));
        registry.Register(new ModuleDefinition(WorkspaceId.Pharmacy, "Pharmacy", "Prescriptions & Dispensing", "💊", "Diagnostics", new[] { PermissionId.PharmacyRead.ToString() }, typeof(PharmacyWorkspaceViewModel), typeof(PharmacyWorkspaceView), 7));
        registry.Register(new ModuleDefinition(WorkspaceId.Billing, "Revenue Cycle", "Patient Invoices, Claims & Payments", "💰", "Financial", new[] { PermissionId.BillingRead.ToString() }, typeof(BillingWorkspaceViewModel), typeof(BillingWorkspaceView), 8));
        registry.Register(new ModuleDefinition(WorkspaceId.Inventory, "Inventory Management", "Medical Stock & Reorder", "📦", "Hospital Operations", new[] { PermissionId.InventoryRead.ToString() }, typeof(InventoryWorkspaceViewModel), typeof(InventoryWorkspaceView), 9));
        registry.Register(new ModuleDefinition(WorkspaceId.Operations, "Facilities", "Wards & Bed Allocations", "🏥", "Hospital Operations", new[] { PermissionId.OperationsRead.ToString() }, typeof(OperationsWorkspaceViewModel), typeof(OperationsWorkspaceView), 10));
        registry.Register(new ModuleDefinition(WorkspaceId.Employees, "Employees", "Staff & Payroll", "👤", "Administration", new[] { PermissionId.EmployeeRead.ToString() }, typeof(EmployeeListViewModel), typeof(EmployeeListView), 11));
        registry.Register(new ModuleDefinition(WorkspaceId.MasterData, "Master Data", "System Catalogs & Lookups", "🗂", "Administration", new[] { PermissionId.MasterDataRead.ToString() }, typeof(MasterDataDashboardViewModel), typeof(MasterDataDashboardView), 12));
        registry.Register(new ModuleDefinition(WorkspaceId.Administration, "Roles & Permissions", "Access Control & Security", "🔐", "Administration", new[] { PermissionId.RbacAdmin.ToString() }, typeof(RoleListViewModel), typeof(RoleManagementView), 13));
        registry.Register(new ModuleDefinition(WorkspaceId.Notifications, "Notifications", "System Alerts & Center", "🔔", "System", new[] { PermissionId.NotificationRead.ToString() }, typeof(NotificationWorkspaceViewModel), typeof(NotificationWorkspaceView), 14));
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (host is not null)
        {
            await host.StopAsync(TimeSpan.FromSeconds(5));
            host.Dispose();
        }

        Log.CloseAndFlush();
        base.OnExit(e);
    }

    private void HandleDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error(e.Exception, "[App] Unhandled WPF Dispatcher Exception.");
        ShowExceptionDialog("Unhandled Dispatcher Exception", e.Exception);
        e.Handled = true;
    }

    private void HandleDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            Log.Error(ex, "[App] Unhandled AppDomain Exception.");
            ShowExceptionDialog("Unhandled AppDomain Exception", ex);
        }
    }

    private void HandleTaskUnhandledException(object? sender, System.Threading.Tasks.UnobservedTaskExceptionEventArgs e)
    {
        Log.Error(e.Exception, "[App] Unhandled TaskScheduler Exception.");
        ShowExceptionDialog("Unhandled Task Exception", e.Exception);
        e.SetObserved();
    }

    private void ShowExceptionDialog(string title, Exception ex)
    {
        string detailText = $"{ex.GetType().Name}: {ex.Message}";
        if (ex.InnerException != null)
        {
            detailText += $"\n\nInner Exception ({ex.InnerException.GetType().Name}): {ex.InnerException.Message}";
        }

        detailText += $"\n\nStack Trace:\n{ex.StackTrace}";

        IDialogService? dialogService = host?.Services.GetService<IDialogService>();
        if (dialogService != null)
        {
            dialogService.ShowError($"{title}: {ex.GetType().Name}", detailText);
        }
        else
        {
            MessageBox.Show(detailText, $"{title}: {ex.GetType().Name}", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
