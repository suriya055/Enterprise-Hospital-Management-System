using Hospital.Desktop.Infrastructure.Appointment;
using Hospital.Desktop.Infrastructure.Authentication;
using Hospital.Desktop.Infrastructure.Authorization;
using Hospital.Desktop.Infrastructure.Billing;
using Hospital.Desktop.Infrastructure.Configuration;
using Hospital.Desktop.Infrastructure.Doctor;
using Hospital.Desktop.Infrastructure.EMR;
using Hospital.Desktop.Infrastructure.Employee;
using Hospital.Desktop.Infrastructure.Inventory;
using Hospital.Desktop.Infrastructure.Laboratory;
using Hospital.Desktop.Infrastructure.MasterData;
using Hospital.Desktop.Infrastructure.Modules;
using Hospital.Desktop.Infrastructure.Notification;
using Hospital.Desktop.Infrastructure.Patient;
using Hospital.Desktop.Infrastructure.Pharmacy;
using Hospital.Desktop.Infrastructure.Reporting;
using Hospital.Desktop.Infrastructure.Services;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hospital.Desktop.Infrastructure;

/// <summary>
/// Registers desktop infrastructure services and module definitions.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddDesktopInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DesktopOptions>(configuration.GetSection(DesktopOptions.SectionName));
        services.AddHttpClient<IAuthenticationApiClient, AuthenticationApiClient>();
        services.AddHttpClient<IRbacApiClient, RbacApiClient>();
        services.AddHttpClient<IMasterDataApiClient, MasterDataApiClient>();
        services.AddHttpClient<IEmployeeApiClient, EmployeeApiClient>();
        services.AddHttpClient<IPatientApiClient, PatientApiClient>();
        services.AddHttpClient<IDoctorApiClient, DoctorApiClient>();
        services.AddHttpClient<IAppointmentApiClient, AppointmentApiClient>();
        services.AddHttpClient<IEmrApiClient, EmrApiClient>();
        services.AddHttpClient<ILabApiClient, LabApiClient>();
        services.AddHttpClient<IPharmacyApiClient, PharmacyApiClient>();
        services.AddHttpClient<IBillingApiClient, BillingApiClient>();
        services.AddHttpClient<IInventoryApiClient, InventoryApiClient>();
        services.AddHttpClient<IReportingApiClient, ReportingApiClient>();
        services.AddHttpClient<INotificationApiClient, NotificationApiClient>();

        services.AddSingleton<IBusyStateService, BusyStateService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<ITokenStore, TokenStore>();
        services.AddSingleton<ISessionManager, SessionManager>();
        services.AddSingleton<IAuthenticationService, AuthenticationService>();
        services.AddSingleton<IModuleRegistry, ModuleRegistry>();

        services.AddSingleton<IPermissionGuard, PermissionGuard>();

        return services;
    }
}
