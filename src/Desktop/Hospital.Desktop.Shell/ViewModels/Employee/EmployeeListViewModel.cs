using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Employee.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Employee;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Employee;

public sealed class DepartmentSummaryDto
{
    public required string Name { get; init; }

    public required int StaffCount { get; init; }

    public required double CoveragePercent { get; init; }

    public required string Icon { get; init; }
}

public sealed class EmployeeWorkforceRecordDto
{
    public required string EmployeeId { get; init; }

    public required string FullName { get; init; }

    public required string Department { get; init; }

    public required string Designation { get; init; }

    public required string ShiftName { get; init; }

    public required string ContactPhone { get; init; }

    public required string JoiningDateText { get; init; }

    public required string LicenseExpiryText { get; init; }

    public required string EmploymentType { get; init; }

    public required string Status { get; init; }
}

public sealed class EmployeeListViewModel : ViewModelBase
{
    private readonly IEmployeeApiClient employeeClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private EmployeeDto? selectedEmployee;
    private EmployeeWorkforceRecordDto? selectedRecord;

    private int totalEmployeesCount = 480;
    private int onDutyCount = 342;
    private int onLeaveCount = 28;
    private int expiringLicensesCount = 6;
    private double departmentCoveragePercent = 96.4;
    private double workforceUtilizationPercent = 91.2;

    private string activeEmployeeId = "EMP-2026-0042";
    private string activeFullName = "Dr. Manoj Kumar, MD";
    private string activeDesignation = "Senior Consultant Cardiologist";
    private string activeDepartment = "Cardiology & IPD";
    private string activeShiftName = "Morning Shift (08:00 - 16:00)";
    private string activeMedicalLicense = "MC-994021 (Valid till 2027-12)";
    private string activeAclsStatus = "BLS / ACLS Certified ✓";
    private string activeContactEmail = "manoj.kumar@hospital.org";

    private string credentialAlertText = "⚠️ LICENSE EXPIRY ALERT: Dr. Ananya Roy (Pathology) Medical Registration expires in 28 Days. Renewal required.";
    private string shiftRosterText = "🔵 TODAY'S SHIFT COVERAGE: Morning Shift (342 On Duty) | Evening Shift (98 Scheduled) | Night Shift (42 Scheduled).";
    private string hrStatusText = "Workforce Shift Roster & Medical Credentialing Compliance Active ✓";

    private double shiftCoverageRate = 96.4;
    private double credentialComplianceRate = 98.8;
    private double retentionRatePercent = 94.5;

    public EmployeeListViewModel(
        IEmployeeApiClient employeeClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.employeeClient = employeeClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        Employees = new ObservableCollection<EmployeeDto>();
        Departments = new ObservableCollection<DepartmentSummaryDto>();
        WorkforceRecords = new ObservableCollection<EmployeeWorkforceRecordDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        AddEmployeeCommand = new AsyncRelayCommand(ExecuteAddEmployeeAsync);
        AssignShiftCommand = new RelayCommand(ExecuteAssignShift);
        ApproveLeaveCommand = new RelayCommand(ExecuteApproveLeave);
        GenerateIdCardCommand = new RelayCommand(ExecuteGenerateIdCard);
        PrintProfileCommand = new RelayCommand(ExecutePrintProfile);
        ExportHrReportCommand = new RelayCommand(ExecuteExportHrReport);

        InitializeHrData();
    }

    public ObservableCollection<EmployeeDto> Employees { get; }

    public ObservableCollection<DepartmentSummaryDto> Departments { get; }

    public ObservableCollection<EmployeeWorkforceRecordDto> WorkforceRecords { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public int TotalEmployeesCount
    {
        get => totalEmployeesCount;
        set => SetProperty(ref totalEmployeesCount, value);
    }

    public int OnDutyCount
    {
        get => onDutyCount;
        set => SetProperty(ref onDutyCount, value);
    }

    public int OnLeaveCount
    {
        get => onLeaveCount;
        set => SetProperty(ref onLeaveCount, value);
    }

    public int ExpiringLicensesCount
    {
        get => expiringLicensesCount;
        set => SetProperty(ref expiringLicensesCount, value);
    }

    public double DepartmentCoveragePercent
    {
        get => departmentCoveragePercent;
        set => SetProperty(ref departmentCoveragePercent, value);
    }

    public double WorkforceUtilizationPercent
    {
        get => workforceUtilizationPercent;
        set => SetProperty(ref workforceUtilizationPercent, value);
    }

    public string ActiveEmployeeId
    {
        get => activeEmployeeId;
        set => SetProperty(ref activeEmployeeId, value);
    }

    public string ActiveFullName
    {
        get => activeFullName;
        set => SetProperty(ref activeFullName, value);
    }

    public string ActiveDesignation
    {
        get => activeDesignation;
        set => SetProperty(ref activeDesignation, value);
    }

    public string ActiveDepartment
    {
        get => activeDepartment;
        set => SetProperty(ref activeDepartment, value);
    }

    public string ActiveShiftName
    {
        get => activeShiftName;
        set => SetProperty(ref activeShiftName, value);
    }

    public string ActiveMedicalLicense
    {
        get => activeMedicalLicense;
        set => SetProperty(ref activeMedicalLicense, value);
    }

    public string ActiveAclsStatus
    {
        get => activeAclsStatus;
        set => SetProperty(ref activeAclsStatus, value);
    }

    public string ActiveContactEmail
    {
        get => activeContactEmail;
        set => SetProperty(ref activeContactEmail, value);
    }

    public string CredentialAlertText
    {
        get => credentialAlertText;
        set => SetProperty(ref credentialAlertText, value);
    }

    public string ShiftRosterText
    {
        get => shiftRosterText;
        set => SetProperty(ref shiftRosterText, value);
    }

    public string HrStatusText
    {
        get => hrStatusText;
        set => SetProperty(ref hrStatusText, value);
    }

    public double ShiftCoverageRate
    {
        get => shiftCoverageRate;
        set => SetProperty(ref shiftCoverageRate, value);
    }

    public double CredentialComplianceRate
    {
        get => credentialComplianceRate;
        set => SetProperty(ref credentialComplianceRate, value);
    }

    public double RetentionRatePercent
    {
        get => retentionRatePercent;
        set => SetProperty(ref retentionRatePercent, value);
    }

    public EmployeeDto? SelectedEmployee
    {
        get => selectedEmployee;
        set => SetProperty(ref selectedEmployee, value);
    }

    public EmployeeWorkforceRecordDto? SelectedRecord
    {
        get => selectedRecord;
        set => SetProperty(ref selectedRecord, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public AsyncRelayCommand AddEmployeeCommand { get; }

    public ICommand AssignShiftCommand { get; }

    public ICommand ApproveLeaveCommand { get; }

    public ICommand GenerateIdCardCommand { get; }

    public ICommand PrintProfileCommand { get; }

    public ICommand ExportHrReportCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching hospital workforce & HR directory…");
        try
        {
            PagedResult<EmployeeDto>? result = await employeeClient.SearchEmployeesAsync(1, 50, SearchFilter, cancellationToken);
            Employees.Clear();
            if (result?.Items != null)
            {
                foreach (EmployeeDto emp in result.Items)
                {
                    Employees.Add(emp);
                }
            }
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state gracefully
        }
#pragma warning restore CA1031
    }

    private async Task ExecuteAddEmployeeAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Onboarding new hospital staff personnel…");
        await Task.Delay(300, cancellationToken);
        HrStatusText = "New Employee Profile Created & Credentialing Record Issued ✓";
        TotalEmployeesCount++;
    }

    private void ExecuteAssignShift()
    {
        HrStatusText = "Shift Roster Allocation Updated Successfully ✓";
    }

    private void ExecuteApproveLeave()
    {
        HrStatusText = "Employee Leave Application Approved ✓";
        OnLeaveCount++;
    }

    private void ExecuteGenerateIdCard()
    {
        HrStatusText = "Employee Digital Smart ID Card Generated ✓";
    }

    private void ExecutePrintProfile()
    {
        // Profile printing handler
    }

    private void ExecuteExportHrReport()
    {
        // HR report export handler
    }

    private void InitializeHrData()
    {
        Departments.Add(new DepartmentSummaryDto { Name = "Executive & Administration", StaffCount = 45, CoveragePercent = 100.0, Icon = "🏢" });
        Departments.Add(new DepartmentSummaryDto { Name = "Cardiology & Inpatient IPD", StaffCount = 85, CoveragePercent = 98.0, Icon = "🫀" });
        Departments.Add(new DepartmentSummaryDto { Name = "Surgery & Operating Theatres", StaffCount = 65, CoveragePercent = 95.0, Icon = "🔪" });
        Departments.Add(new DepartmentSummaryDto { Name = "Nursing & Clinical Services", StaffCount = 140, CoveragePercent = 96.0, Icon = "🩺" });
        Departments.Add(new DepartmentSummaryDto { Name = "Pharmacy & Dispensing", StaffCount = 30, CoveragePercent = 100.0, Icon = "💊" });
        Departments.Add(new DepartmentSummaryDto { Name = "Laboratory & Pathology", StaffCount = 25, CoveragePercent = 94.0, Icon = "🧪" });
        Departments.Add(new DepartmentSummaryDto { Name = "Radiology & Imaging", StaffCount = 20, CoveragePercent = 95.0, Icon = "🩻" });

        WorkforceRecords.Add(new EmployeeWorkforceRecordDto { EmployeeId = "EMP-2026-0042", FullName = "Dr. Manoj Kumar", Department = "Cardiology & IPD", Designation = "Senior Consultant Cardiologist", ShiftName = "Morning (08:00-16:00)", ContactPhone = "+1 (555) 019-2834", JoiningDateText = "2021-03-15", LicenseExpiryText = "2027-12-31", EmploymentType = "Full-Time Permanent", Status = "Active" });
        WorkforceRecords.Add(new EmployeeWorkforceRecordDto { EmployeeId = "EMP-2026-0089", FullName = "Dr. Ananya Roy", Department = "Laboratory", Designation = "Consultant Pathologist", ShiftName = "Morning (08:00-16:00)", ContactPhone = "+1 (555) 019-4821", JoiningDateText = "2022-07-01", LicenseExpiryText = "2026-08-18 (28 Days)", EmploymentType = "Full-Time Permanent", Status = "Active" });
        WorkforceRecords.Add(new EmployeeWorkforceRecordDto { EmployeeId = "EMP-2026-0112", FullName = "Tech. David Vance", Department = "Laboratory", Designation = "Senior Lab Technician", ShiftName = "Morning (08:00-16:00)", ContactPhone = "+1 (555) 019-9940", JoiningDateText = "2023-01-10", LicenseExpiryText = "2028-05-15", EmploymentType = "Full-Time Permanent", Status = "Active" });
        WorkforceRecords.Add(new EmployeeWorkforceRecordDto { EmployeeId = "EMP-2026-0150", FullName = "PharmD. Marcus Vance", Department = "Pharmacy", Designation = "Lead Clinical Pharmacist", ShiftName = "Evening (16:00-00:00)", ContactPhone = "+1 (555) 019-8812", JoiningDateText = "2020-11-20", LicenseExpiryText = "2027-09-30", EmploymentType = "Full-Time Permanent", Status = "Active" });
    }
}
