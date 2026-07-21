using System.Net.Http;
using System.Windows.Controls;
using Hospital.Application.Authentication.Models;
using Hospital.Desktop.Infrastructure;
using Hospital.Desktop.Infrastructure.Authentication;
using Hospital.Desktop.Infrastructure.Configuration;
using Hospital.Desktop.Infrastructure.Services;
using Hospital.Desktop.Shared.Services;
using Hospital.Desktop.Shell.ViewModels.Authentication;
using Hospital.Desktop.Shell.ViewModels.MasterData;
using Hospital.Desktop.Shell.ViewModels.Operations;
using Hospital.Desktop.Shell.ViewModels.Reporting;
using Hospital.Desktop.Shell.Views;
using Hospital.Desktop.Shell.Views.Reporting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;
using WpfApp = System.Windows.Application;

namespace Hospital.IntegrationTests.Desktop;

public sealed class WpfDesktopE2EExecutionTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> apiFactory;

    public WpfDesktopE2EExecutionTests(WebApplicationFactory<Program> apiFactory)
    {
        this.apiFactory = apiFactory;
    }

    [Fact]
    public async Task Real_WPF_Desktop_LoginCommand_Authenticates_StoresTokens_And_Navigates_To_ReportingWorkspaceView()
    {
        // 1. Create WebApplicationFactory live test HTTP client
        HttpClient testServerClient = apiFactory.CreateClient();

        // 2. Build configuration matching desktop app settings
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Desktop:ApiBaseAddress"] = "http://localhost:5000",
                ["Desktop:DeploymentModel"] = "SelfHosted"
            })
            .Build();

        // 3. Build real WPF Dependency Injection Service Provider using real AddDesktopInfrastructure
        var services = new ServiceCollection();
        services.AddDesktopInfrastructure(configuration);

        // Override IAuthenticationApiClient to route via WebApplicationFactory test HTTP client
        services.AddSingleton<IAuthenticationApiClient>(sp =>
            new AuthenticationApiClient(testServerClient, sp.GetRequiredService<IOptions<DesktopOptions>>()));

        // Register ViewModels
        services.AddTransient<LoginViewModel>();
        services.AddTransient<ForgotPasswordViewModel>();
        services.AddTransient<ResetPasswordViewModel>();
        services.AddTransient<ChangePasswordViewModel>();
        services.AddTransient<SessionExpiredViewModel>();
        services.AddTransient<ReportingWorkspaceViewModel>();
        services.AddTransient<MasterDataDashboardViewModel>();
        services.AddTransient<OperationsWorkspaceViewModel>();

        var serviceProvider = services.BuildServiceProvider();

        // 4. Execute real WPF execution flow on an STA Thread (required for WPF controls)
        var tcs = new TaskCompletionSource<bool>();

        var staThread = new Thread(() =>
        {
            try
            {
                // Initialize Application.Current Application Resources for XAML StaticResource converters
                if (WpfApp.Current == null)
                {
                    _ = new WpfApp();
                }

                if (WpfApp.Current is not null && !WpfApp.Current.Resources.Contains("BoolToVisibility"))
                {
                    WpfApp.Current.Resources.Add("BoolToVisibility", new BooleanToVisibilityConverter());
                }

                // Resolve WPF components
                var tokenStore = (TokenStore)serviceProvider.GetRequiredService<ITokenStore>();
                var navigationService = (NavigationService)serviceProvider.GetRequiredService<Hospital.Desktop.Shared.Services.INavigationService>();
                var loginViewModel = serviceProvider.GetRequiredService<LoginViewModel>();
                var forgotPasswordVm = serviceProvider.GetRequiredService<ForgotPasswordViewModel>();
                var resetPasswordVm = serviceProvider.GetRequiredService<ResetPasswordViewModel>();
                var changePasswordVm = serviceProvider.GetRequiredService<ChangePasswordViewModel>();
                var sessionExpiredVm = serviceProvider.GetRequiredService<SessionExpiredViewModel>();
                var reportingVm = serviceProvider.GetRequiredService<ReportingWorkspaceViewModel>();
                var masterDataVm = serviceProvider.GetRequiredService<MasterDataDashboardViewModel>();
                var operationsVm = serviceProvider.GetRequiredService<OperationsWorkspaceViewModel>();

                // Instantiate MainWindow
                var mainWindow = new MainWindow(
                    navigationService,
                    loginViewModel,
                    forgotPasswordVm,
                    resetPasswordVm,
                    changePasswordVm,
                    sessionExpiredVm,
                    reportingVm,
                    masterDataVm,
                    operationsVm);

                // Set credentials on LoginViewModel
                loginViewModel.Identifier = "admin@hospital.com";
                loginViewModel.Password = "Admin@123";

                // Verify CanLogin()
                Assert.True(loginViewModel.LoginCommand.CanExecute(null));

                // Execute real LoginCommand
                loginViewModel.LoginCommand.Execute(null);

                // Wait up to 5 seconds for async HTTP POST & navigation to complete
                int elapsedMs = 0;
                while (!tokenStore.IsAuthenticated && elapsedMs < 5000)
                {
                    Thread.Sleep(50);
                    elapsedMs += 50;
                }

                // Assertions on REAL WPF Component Instances
                Assert.True(tokenStore.IsAuthenticated, "TokenStore must be authenticated after LoginCommand execution.");
                Assert.Equal("Dashboard", navigationService.CurrentLocation);
                Assert.Equal(typeof(ReportingWorkspaceView), mainWindow.CurrentContentHost.Content?.GetType());

                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        staThread.SetApartmentState(ApartmentState.STA);
        staThread.Start();

        bool success = await tcs.Task;
        Assert.True(success);
    }
}
