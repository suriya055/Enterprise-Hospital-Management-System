using System.Windows;
using Hospital.Desktop.Infrastructure;
using Hospital.Desktop.Shared.Services;
using Hospital.Desktop.Shell.ViewModels;
using Hospital.Desktop.Shell.ViewModels.Authentication;
using Hospital.Desktop.Shell.ViewModels.MasterData;
using Hospital.Desktop.Shell.ViewModels.Operations;
using Hospital.Desktop.Shell.ViewModels.Reporting;
using Hospital.Desktop.Shell.Views;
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

        Log.Logger = SerilogBootstrapper.CreateBootstrapLogger();
        DispatcherUnhandledException += HandleDispatcherUnhandledException;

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

                // Shell
                services.AddSingleton<ShellViewModel>();
                services.AddSingleton<MainWindow>();

                // Authentication ViewModels
                services.AddTransient<LoginViewModel>();
                services.AddTransient<ForgotPasswordViewModel>();
                services.AddTransient<ResetPasswordViewModel>();
                services.AddTransient<ChangePasswordViewModel>();
                services.AddTransient<SessionExpiredViewModel>();

                // Workspace ViewModels
                services.AddTransient<MasterDataDashboardViewModel>();
                services.AddTransient<OperationsWorkspaceViewModel>();
                services.AddTransient<ReportingWorkspaceViewModel>();
            })
            .Build();

        await host.StartAsync();

        MainWindow window = host.Services.GetRequiredService<MainWindow>();
        window.DataContext = host.Services.GetRequiredService<ShellViewModel>();
        window.Show();

        // Navigate to login on startup
        var navigation = host.Services.GetRequiredService<INavigationService>();
        navigation.NavigateTo("Login");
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
        Log.Error(e.Exception, "Unhandled desktop exception.");
        IDialogService? dialogService = host?.Services.GetService<IDialogService>();
        dialogService?.ShowError(
            "Unexpected Error",
            "The operation could not be completed. Contact support if the problem continues.");
        e.Handled = true;
    }
}
