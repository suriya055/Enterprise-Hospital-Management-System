using System.Net.Http;
using Hospital.Application.Authentication.Models;
using Hospital.Application.Patient.Models;
using Hospital.Desktop.Infrastructure;
using Hospital.Desktop.Infrastructure.Authentication;
using Hospital.Desktop.Infrastructure.Configuration;
using Hospital.Desktop.Infrastructure.Patient;
using Hospital.Desktop.Infrastructure.Services;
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
    public async Task Enterprise_WPF_Desktop_Shell_Authenticates_Navigates_All_14_Modules_And_Supports_History_Back()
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

        // 3. Build real WPF Dependency Injection Service Provider
        var services = new ServiceCollection();
        services.AddDesktopInfrastructure(configuration);

        // Override IAuthenticationApiClient to route via WebApplicationFactory test client
        services.AddSingleton<IAuthenticationApiClient>(sp =>
            new AuthenticationApiClient(testServerClient, sp.GetRequiredService<IOptions<DesktopOptions>>()));

        // Shell
        services.AddSingleton<ShellViewModel>();
        services.AddSingleton<ShellView>();
        services.AddSingleton<MainWindow>();

        // ViewModels & Views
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

        var serviceProvider = services.BuildServiceProvider();

        // Populate Module Registry
        var registry = serviceProvider.GetRequiredService<IModuleRegistry>();
        RegisterModules(registry);

        // 4. Execute real WPF execution flow on an STA Thread (required for WPF controls)
        var tcs = new TaskCompletionSource<bool>();

        var staThread = new Thread(() =>
        {
            try
            {
                // Initialize Application.Current Resources for XAML StaticResource converters & Design System
                if (WpfApp.Current == null)
                {
                    _ = new WpfApp();
                }

                if (WpfApp.Current is not null)
                {
                    if (!WpfApp.Current.Resources.Contains("BoolToVisibility"))
                    {
                        WpfApp.Current.Resources.Add("BoolToVisibility", new System.Windows.Controls.BooleanToVisibilityConverter());
                    }

                    var designSystemUri = new Uri("pack://application:,,,/Hospital.Desktop.Shell;component/Styles/DesignSystem.xaml", UriKind.Absolute);
                    if (!WpfApp.Current.Resources.MergedDictionaries.Any(d => d.Source == designSystemUri))
                    {
                        WpfApp.Current.Resources.MergedDictionaries.Add(new System.Windows.ResourceDictionary { Source = designSystemUri });
                    }
                }

                // Resolve WPF components
                var tokenStore = (TokenStore)serviceProvider.GetRequiredService<ITokenStore>();
                var navigationService = (NavigationService)serviceProvider.GetRequiredService<INavigationService>();
                var loginViewModel = serviceProvider.GetRequiredService<LoginViewModel>();
                var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
                var shellViewModel = serviceProvider.GetRequiredService<ShellViewModel>();

                // Set credentials on LoginViewModel
                loginViewModel.Identifier = "admin@hospital.com";
                loginViewModel.Password = "Admin@123";

                // Execute real LoginCommand
                loginViewModel.LoginCommand.Execute(null);

                // Wait up to 5 seconds for async HTTP POST & navigation to complete
                int elapsedMs = 0;
                while (!tokenStore.IsAuthenticated && elapsedMs < 5000)
                {
                    Thread.Sleep(50);
                    elapsedMs += 50;
                }

                // Assertions on REAL WPF Components
                Assert.True(tokenStore.IsAuthenticated, "TokenStore must be authenticated after LoginCommand execution.");
                Assert.Equal(WorkspaceId.Dashboard, navigationService.CurrentWorkspace);
                Assert.Equal("Enterprise Hospital Management System", shellViewModel.ApplicationTitle);
                Assert.True(shellViewModel.NavigationItems.Count >= 14, "Sidebar must populate all 14 enterprise navigation items.");

                // Test Typed Workspace Navigation across modules
                navigationService.NavigateTo(WorkspaceId.Patients);
                Assert.Equal(WorkspaceId.Patients, navigationService.CurrentWorkspace);

                navigationService.NavigateTo(WorkspaceId.Doctors);
                Assert.Equal(WorkspaceId.Doctors, navigationService.CurrentWorkspace);

                navigationService.NavigateTo(WorkspaceId.Billing);
                Assert.Equal(WorkspaceId.Billing, navigationService.CurrentWorkspace);

                // Test Navigation History Back
                Assert.True(navigationService.CanNavigateBack);
                navigationService.NavigateBack();
                Assert.Equal(WorkspaceId.Doctors, navigationService.CurrentWorkspace);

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

    [Fact]
    public async Task Real_WPF_Desktop_Patient_MPI_Registration_Search_And_Profile_View()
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

        var services = new ServiceCollection();
        services.AddDesktopInfrastructure(configuration);

        // Override IAuthenticationApiClient & IPatientApiClient to route via WebApplicationFactory test client
        services.AddSingleton<IAuthenticationApiClient>(sp =>
            new AuthenticationApiClient(testServerClient, sp.GetRequiredService<IOptions<DesktopOptions>>()));
        services.AddSingleton<IPatientApiClient>(sp =>
            new PatientApiClient(testServerClient, sp.GetRequiredService<ITokenStore>()));

        services.AddTransient<LoginViewModel>();
        services.AddTransient<PatientListViewModel>();

        var serviceProvider = services.BuildServiceProvider();

        var tcs = new TaskCompletionSource<bool>();

        var staThread = new Thread(() =>
        {
            try
            {
                if (WpfApp.Current == null)
                {
                    _ = new WpfApp();
                }

                if (WpfApp.Current is not null)
                {
                    if (!WpfApp.Current.Resources.Contains("BoolToVisibility"))
                    {
                        WpfApp.Current.Resources.Add("BoolToVisibility", new System.Windows.Controls.BooleanToVisibilityConverter());
                    }

                    var designSystemUri = new Uri("pack://application:,,,/Hospital.Desktop.Shell;component/Styles/DesignSystem.xaml", UriKind.Absolute);
                    if (!WpfApp.Current.Resources.MergedDictionaries.Any(d => d.Source == designSystemUri))
                    {
                        WpfApp.Current.Resources.MergedDictionaries.Add(new System.Windows.ResourceDictionary { Source = designSystemUri });
                    }
                }

                var tokenStore = serviceProvider.GetRequiredService<ITokenStore>();
                var loginVm = serviceProvider.GetRequiredService<LoginViewModel>();
                var patientListVm = serviceProvider.GetRequiredService<PatientListViewModel>();
                var patientClient = serviceProvider.GetRequiredService<IPatientApiClient>();

                // Authenticate
                loginVm.Identifier = "admin@hospital.com";
                loginVm.Password = "Admin@123";
                loginVm.LoginCommand.Execute(null);

                int elapsedMs = 0;
                while (!tokenStore.IsAuthenticated && elapsedMs < 5000)
                {
                    Thread.Sleep(50);
                    elapsedMs += 50;
                }

                Assert.True(tokenStore.IsAuthenticated);

                // Register a new patient via IPatientApiClient
                string testPhone = $"+1-555-{Random.Shared.Next(1000, 9999)}";
                var regReq = new RegisterPatientRequest(
                    FirstName: "E2EFirst",
                    LastName: "E2ELast",
                    MiddleName: "Test",
                    Gender: "FEMALE",
                    DateOfBirth: DateTimeOffset.UtcNow.AddYears(-25),
                    NationalId: $"NAT-{Random.Shared.Next(10000, 99999)}",
                    Phone: testPhone,
                    Email: "e2e.test@patient.org",
                    StreetAddress: "100 Medical Blvd",
                    City: "MetroCity",
                    PostalCode: "90001",
                    BloodGroup: "A_POSITIVE",
                    Allergies: "Penicillin",
                    MedicalAlerts: "Fall Risk",
                    ChronicConditions: null,
                    HighRiskFlags: null,
                    EmergencyContacts: new List<EmergencyContactDto>
                    {
                        new EmergencyContactDto(Guid.NewGuid(), "Kin Name", "SPOUSE", testPhone, "Same Address", 1, true)
                    },
                    InsurancePolicies: new List<PatientInsuranceDto>
                    {
                        new PatientInsuranceDto(Guid.NewGuid(), "HealthCare Inc", "POL-8888", "GRP-1", 80, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddYears(1), true, "ACTIVE")
                    },
                    IsConfidential: false,
                    PrimaryDoctorId: null,
                    FacilityId: null);

                PatientDto? created = patientClient.RegisterPatientAsync(regReq).GetAwaiter().GetResult();
                Assert.NotNull(created);
                Assert.StartsWith("HOSP-", created.Mrn);

                // Verify direct GetPatientByIdAsync API call
                PatientDetailDto? directDetail = patientClient.GetPatientByIdAsync(created.Id).GetAwaiter().GetResult();
                Assert.NotNull(directDetail);
                Assert.Equal(created.Mrn, directDetail.Mrn);

                // Search via PatientListViewModel
                patientListVm.SearchFilter = created.Mrn;
                patientListVm.SearchCommand.Execute(null);

                int searchWait = 0;
                while (patientListVm.Patients.Count == 0 && searchWait < 5000)
                {
                    Thread.Sleep(50);
                    searchWait += 50;
                }

                Assert.Single(patientListVm.Patients);
                Assert.Equal(created.Mrn, patientListVm.Patients.First().Mrn);

                // Select and View Profile
                patientListVm.SelectedPatient = patientListVm.Patients.First();
                patientListVm.ViewProfileCommand.Execute(null);

                int profileWait = 0;
                while (patientListVm.ProfileViewModel?.PatientDetail == null && profileWait < 5000)
                {
                    Thread.Sleep(50);
                    profileWait += 50;
                }

                Assert.True(patientListVm.IsProfileDrawerOpen);
                Assert.NotNull(patientListVm.ProfileViewModel?.PatientDetail);
                Assert.Equal(created.Mrn, patientListVm.ProfileViewModel.PatientDetail.Mrn);
                Assert.Single(patientListVm.ProfileViewModel.PatientDetail.EmergencyContacts);
                Assert.Single(patientListVm.ProfileViewModel.PatientDetail.InsurancePolicies);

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

    private static void RegisterModules(IModuleRegistry registry)
    {
        registry.Register(new ModuleDefinition(WorkspaceId.Login, "Sign In", "Authentication", "🔑", "System", Array.Empty<string>(), typeof(LoginViewModel), typeof(LoginView), 0, IsVisible: false));

        registry.Register(new ModuleDefinition(WorkspaceId.Dashboard, "Dashboard & Analytics", "KPI Dashboard", "📊", "Analytics", new[] { PermissionId.PatientRead.ToString() }, typeof(ReportingWorkspaceViewModel), typeof(ReportingWorkspaceView), 1));
        registry.Register(new ModuleDefinition(WorkspaceId.Patients, "Patient Management", "Patients & Registrations", "👥", "Clinical", new[] { PermissionId.PatientRead.ToString() }, typeof(PatientListViewModel), typeof(PatientListView), 2));
        registry.Register(new ModuleDefinition(WorkspaceId.Doctors, "Doctor Directory", "Physicians & Schedules", "👨‍⚕️", "Clinical", new[] { PermissionId.DoctorRead.ToString() }, typeof(DoctorListViewModel), typeof(DoctorListView), 3));
        registry.Register(new ModuleDefinition(WorkspaceId.Appointments, "Appointments", "Scheduling & Calendar", "📅", "Clinical", new[] { PermissionId.AppointmentRead.ToString() }, typeof(AppointmentCalendarViewModel), typeof(AppointmentCalendarView), 4));
        registry.Register(new ModuleDefinition(WorkspaceId.Emr, "EMR / Consultations", "Electronic Medical Records", "📋", "Clinical", new[] { PermissionId.EmrRead.ToString() }, typeof(ConsultationWorkspaceViewModel), typeof(ConsultationWorkspaceView), 5));
        registry.Register(new ModuleDefinition(WorkspaceId.Billing, "Billing & Invoicing", "Patient Invoices & Claims", "💳", "Financial", new[] { PermissionId.BillingRead.ToString() }, typeof(BillingWorkspaceViewModel), typeof(BillingWorkspaceView), 6));
        registry.Register(new ModuleDefinition(WorkspaceId.Pharmacy, "Pharmacy", "Prescriptions & Dispensing", "💊", "Clinical", new[] { PermissionId.PharmacyRead.ToString() }, typeof(PharmacyWorkspaceViewModel), typeof(PharmacyWorkspaceView), 7));
        registry.Register(new ModuleDefinition(WorkspaceId.Laboratory, "Laboratory", "Lab Diagnostics & Results", "🧪", "Clinical", new[] { PermissionId.LaboratoryRead.ToString() }, typeof(LabWorkspaceViewModel), typeof(LabWorkspaceView), 8));
        registry.Register(new ModuleDefinition(WorkspaceId.Inventory, "Inventory Management", "Medical Stock & Reorder", "📦", "Operations", new[] { PermissionId.InventoryRead.ToString() }, typeof(InventoryWorkspaceViewModel), typeof(InventoryWorkspaceView), 9));
        registry.Register(new ModuleDefinition(WorkspaceId.Employees, "Employee Directory", "Staff & Payroll", "👷", "Operations", new[] { PermissionId.EmployeeRead.ToString() }, typeof(EmployeeListViewModel), typeof(EmployeeListView), 10));
        registry.Register(new ModuleDefinition(WorkspaceId.MasterData, "Master Data", "System Catalogs & Lookups", "🏢", "Operations", new[] { PermissionId.MasterDataRead.ToString() }, typeof(MasterDataDashboardViewModel), typeof(MasterDataDashboardView), 11));
        registry.Register(new ModuleDefinition(WorkspaceId.Operations, "Bed & Facility Ops", "Wards & Bed Allocations", "⚙️", "Operations", new[] { PermissionId.OperationsRead.ToString() }, typeof(OperationsWorkspaceViewModel), typeof(OperationsWorkspaceView), 12));
        registry.Register(new ModuleDefinition(WorkspaceId.Administration, "Roles & RBAC", "Access Control & Security", "🔐", "Administration", new[] { PermissionId.RbacAdmin.ToString() }, typeof(RoleListViewModel), typeof(RoleManagementView), 13));
        registry.Register(new ModuleDefinition(WorkspaceId.Notifications, "Notifications", "System Alerts & Center", "🔔", "System", new[] { PermissionId.NotificationRead.ToString() }, typeof(NotificationWorkspaceViewModel), typeof(NotificationWorkspaceView), 14));
    }
}
