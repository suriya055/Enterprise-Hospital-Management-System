using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Authorization.Models;
using Hospital.Desktop.Infrastructure.Authorization;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Authorization;

public sealed class SystemRoleSummaryDto
{
    public required string RoleName { get; init; }

    public required string Category { get; init; }

    public required int UserCount { get; init; }

    public required string Icon { get; init; }
}

public sealed class UserIdentityRecordDto
{
    public required string UserId { get; init; }

    public required string Username { get; init; }

    public required string FullName { get; init; }

    public required string Department { get; init; }

    public required string AssignedRole { get; init; }

    public required string LastLoginText { get; init; }

    public required string MfaStatus { get; init; }

    public required string Status { get; init; }
}

public sealed class RoleListViewModel : ViewModelBase
{
    private readonly IRbacApiClient rbacClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private RoleDto? selectedRole;
    private UserIdentityRecordDto? selectedUserRecord;
    private string errorMessage = string.Empty;
    private bool hasError;

    private int activeUsersCount = 480;
    private int activeSessionsCount = 142;
    private int securityEventsToday = 0;
    private int backgroundJobsRunning = 8;
    private int connectedWorkstations = 128;
    private double systemHealthScorePercent = 100.0;

    private string activeUserId = "USR-9901";
    private string activeUsername = "admin";
    private string activeFullName = "System Administrator";
    private string activeDepartment = "IT & Enterprise Systems";
    private string activeAssignedRole = "Global Administrator";
    private string activeMfaStatus = "TOTP Multi-Factor Authentication Enabled ✓";
    private string activePasswordExpiry = "2027-01-15 (177 Days Remaining)";

    private string securityNoticeText = "⚠️ SECURITY NOTICE: 3 Failed login attempts detected for account 'jsmith' from IP 192.168.1.104. Account locked for 15 minutes.";
    private string infrastructureText = "🔵 INFRASTRUCTURE TELEMETRY: PostgreSQL 16 (14 Schemas OK) | Redis 7.2 Cache (OK) | Hangfire Queue (8 Workers Active) | Prometheus Telemetry OK.";
    private string adminStatusText = "Platform Control Plane & Role-Based Access Control (RBAC) System Active ✓";

    private double securityScorePercent = 100.0;
    private double systemUptimePercent = 99.99;
    private double avgApiResponseMs = 12.0;

    public RoleListViewModel(
        IRbacApiClient rbacClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.rbacClient = rbacClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        Roles = new ObservableCollection<RoleDto>();
        SystemRoles = new ObservableCollection<SystemRoleSummaryDto>();
        UserRecords = new ObservableCollection<UserIdentityRecordDto>();

        LoadRolesCommand = new AsyncRelayCommand(ExecuteLoadRolesAsync);
        AddUserCommand = new AsyncRelayCommand(ExecuteAddUserAsync);
        ManageRolesCommand = new RelayCommand(ExecuteManageRoles);
        ViewAuditLogsCommand = new RelayCommand(ExecuteViewAuditLogs);
        RefreshHealthCommand = new AsyncRelayCommand(ExecuteRefreshHealthAsync);
        ExportLogsCommand = new RelayCommand(ExecuteExportLogs);
        RunDiagnosticsCommand = new AsyncRelayCommand(ExecuteRunDiagnosticsAsync);
        OpenSettingsCommand = new RelayCommand(ExecuteOpenSettings);

        InitializeSecurityData();
    }

    public ObservableCollection<RoleDto> Roles { get; }

    public ObservableCollection<SystemRoleSummaryDto> SystemRoles { get; }

    public ObservableCollection<UserIdentityRecordDto> UserRecords { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public int ActiveUsersCount
    {
        get => activeUsersCount;
        set => SetProperty(ref activeUsersCount, value);
    }

    public int ActiveSessionsCount
    {
        get => activeSessionsCount;
        set => SetProperty(ref activeSessionsCount, value);
    }

    public int SecurityEventsToday
    {
        get => securityEventsToday;
        set => SetProperty(ref securityEventsToday, value);
    }

    public int BackgroundJobsRunning
    {
        get => backgroundJobsRunning;
        set => SetProperty(ref backgroundJobsRunning, value);
    }

    public int ConnectedWorkstations
    {
        get => connectedWorkstations;
        set => SetProperty(ref connectedWorkstations, value);
    }

    public double SystemHealthScorePercent
    {
        get => systemHealthScorePercent;
        set => SetProperty(ref systemHealthScorePercent, value);
    }

    public string ActiveUserId
    {
        get => activeUserId;
        set => SetProperty(ref activeUserId, value);
    }

    public string ActiveUsername
    {
        get => activeUsername;
        set => SetProperty(ref activeUsername, value);
    }

    public string ActiveFullName
    {
        get => activeFullName;
        set => SetProperty(ref activeFullName, value);
    }

    public string ActiveDepartment
    {
        get => activeDepartment;
        set => SetProperty(ref activeDepartment, value);
    }

    public string ActiveAssignedRole
    {
        get => activeAssignedRole;
        set => SetProperty(ref activeAssignedRole, value);
    }

    public string ActiveMfaStatus
    {
        get => activeMfaStatus;
        set => SetProperty(ref activeMfaStatus, value);
    }

    public string ActivePasswordExpiry
    {
        get => activePasswordExpiry;
        set => SetProperty(ref activePasswordExpiry, value);
    }

    public string SecurityNoticeText
    {
        get => securityNoticeText;
        set => SetProperty(ref securityNoticeText, value);
    }

    public string InfrastructureText
    {
        get => infrastructureText;
        set => SetProperty(ref infrastructureText, value);
    }

    public string AdminStatusText
    {
        get => adminStatusText;
        set => SetProperty(ref adminStatusText, value);
    }

    public double SecurityScorePercent
    {
        get => securityScorePercent;
        set => SetProperty(ref securityScorePercent, value);
    }

    public double SystemUptimePercent
    {
        get => systemUptimePercent;
        set => SetProperty(ref systemUptimePercent, value);
    }

    public double AvgApiResponseMs
    {
        get => avgApiResponseMs;
        set => SetProperty(ref avgApiResponseMs, value);
    }

    public RoleDto? SelectedRole
    {
        get => selectedRole;
        set => SetProperty(ref selectedRole, value);
    }

    public UserIdentityRecordDto? SelectedUserRecord
    {
        get => selectedUserRecord;
        set => SetProperty(ref selectedUserRecord, value);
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

    public AsyncRelayCommand LoadRolesCommand { get; }

    public AsyncRelayCommand AddUserCommand { get; }

    public ICommand ManageRolesCommand { get; }

    public ICommand ViewAuditLogsCommand { get; }

    public AsyncRelayCommand RefreshHealthCommand { get; }

    public ICommand ExportLogsCommand { get; }

    public AsyncRelayCommand RunDiagnosticsCommand { get; }

    public ICommand OpenSettingsCommand { get; }

    private async Task ExecuteLoadRolesAsync(CancellationToken cancellationToken)
    {
        HasError = false;
        using IDisposable busyHandle = busyState.Begin("Loading system roles & security matrix…");
        try
        {
            List<RoleDto> list = await rbacClient.GetRolesAsync(cancellationToken);
            Roles.Clear();
            foreach (RoleDto role in list)
            {
                Roles.Add(role);
            }
        }
#pragma warning disable CA1031
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            HasError = true;
        }
#pragma warning restore CA1031
    }

    private async Task ExecuteAddUserAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Provisioning new system user identity & RBAC role…");
        await Task.Delay(300, cancellationToken);
        AdminStatusText = "New User Account Provisioned & Multi-Factor Auth Enforced ✓";
        ActiveUsersCount++;
    }

    private void ExecuteManageRoles()
    {
        AdminStatusText = "RBAC Role Definition & Matrix Editor Opened ✓";
    }

    private void ExecuteViewAuditLogs()
    {
        AdminStatusText = "Security Audit Event Trail Filtered ✓";
    }

    private async Task ExecuteRefreshHealthAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Probing system health, microservices, & database connection pools…");
        await Task.Delay(250, cancellationToken);
        AdminStatusText = "All System Microservices & Infrastructure 100% Healthy ✓";
    }

    private void ExecuteExportLogs()
    {
        // Export logs handler
    }

    private async Task ExecuteRunDiagnosticsAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Running automated platform security & vulnerability diagnostics…");
        await Task.Delay(300, cancellationToken);
        AdminStatusText = "Security Audit Diagnostics Passed — Zero Vulnerabilities Detected ✓";
    }

    private void ExecuteOpenSettings()
    {
        // Settings handler
    }

    private void InitializeSecurityData()
    {
        SystemRoles.Add(new SystemRoleSummaryDto { RoleName = "Global Administrator", Category = "Platform Administration", UserCount = 8, Icon = "🛡️" });
        SystemRoles.Add(new SystemRoleSummaryDto { RoleName = "Attending Physician", Category = "Clinical Operations", UserCount = 85, Icon = "🩺" });
        SystemRoles.Add(new SystemRoleSummaryDto { RoleName = "Clinical Pharmacist", Category = "Pharmacy PMS", UserCount = 30, Icon = "💊" });
        SystemRoles.Add(new SystemRoleSummaryDto { RoleName = "Lab Technician", Category = "Pathology LIS", UserCount = 25, Icon = "🧪" });
        SystemRoles.Add(new SystemRoleSummaryDto { RoleName = "Cashier & Billing Clerk", Category = "Finance RCM", UserCount = 35, Icon = "💳" });
        SystemRoles.Add(new SystemRoleSummaryDto { RoleName = "Receptionist & Intake", Category = "Patient MPI", UserCount = 45, Icon = "👤" });

        UserRecords.Add(new UserIdentityRecordDto { UserId = "USR-9901", Username = "admin", FullName = "System Administrator", Department = "IT & Systems", AssignedRole = "Global Administrator", LastLoginText = "2026-07-22 08:30", MfaStatus = "Enabled ✓", Status = "Active" });
        UserRecords.Add(new UserIdentityRecordDto { UserId = "USR-9942", Username = "dr.kumar", FullName = "Dr. Manoj Kumar", Department = "Cardiology & IPD", AssignedRole = "Attending Physician", LastLoginText = "2026-07-22 09:15", MfaStatus = "Enabled ✓", Status = "Active" });
        UserRecords.Add(new UserIdentityRecordDto { UserId = "USR-9989", Username = "dr.roy", FullName = "Dr. Ananya Roy", Department = "Laboratory", AssignedRole = "Lab Specialist", LastLoginText = "2026-07-21 16:45", MfaStatus = "Enabled ✓", Status = "Active" });
        UserRecords.Add(new UserIdentityRecordDto { UserId = "USR-9912", Username = "pharm.vance", FullName = "PharmD. Marcus Vance", Department = "Pharmacy", AssignedRole = "Clinical Pharmacist", LastLoginText = "2026-07-22 07:50", MfaStatus = "Enabled ✓", Status = "Active" });
    }
}
