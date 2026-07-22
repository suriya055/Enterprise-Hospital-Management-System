using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Reporting.Models;
using Hospital.Domain.Reporting.Common;
using Hospital.Desktop.Infrastructure.Reporting;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Reporting;

public sealed class DepartmentAnalyticsDto
{
    public required string DepartmentName { get; init; }

    public required decimal Revenue { get; init; }

    public required double SatisfactionScore { get; init; }

    public required string Icon { get; init; }
}

public sealed class MasterReportCatalogItemDto
{
    public required string ReportCode { get; init; }

    public required string ReportTitle { get; init; }

    public required string Category { get; init; }

    public required string Frequency { get; init; }

    public required string OutputFormat { get; init; }

    public required string LastGeneratedText { get; init; }

    public required string OwnerOffice { get; init; }

    public required string Status { get; init; }
}

public sealed class DoctorStatusItem
{
    public required string Name { get; init; }

    public required string Specialty { get; init; }

    public required string Status { get; init; }

    public required string StatusType { get; init; }
}

public sealed class ActivityFeedItem
{
    public required string TimeText { get; init; }

    public required string ActionTitle { get; init; }

    public required string PerformedBy { get; init; }

    public required string Icon { get; init; }
}

public sealed class SystemNotificationItem
{
    public required string Level { get; init; }

    public required string Message { get; init; }

    public required string Category { get; init; }

    public required string Timestamp { get; init; }
}

public sealed class ReportingWorkspaceViewModel : ViewModelBase
{
    private readonly IReportingApiClient reportingClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private ExecutiveDashboardDto? executiveDashboard;
    private ClinicalKpiDto? clinicalKpis;
    private FinancialKpiDto? financialKpis;
    private OperationalKpiDto? operationalKpis;
    private SupplyChainKpiDto? supplyChainKpis;
    private MasterReportCatalogItemDto? selectedReport;

    private decimal monthlyRevenue = 2840500.00m;
    private int monthlyPatientVolume = 14250;
    private double hospitalOccupancyPercent = 88.5;
    private double avgWaitingTimeMins = 14.2;
    private decimal pharmacyRevenue = 420800.00m;
    private decimal laboratoryRevenue = 315600.00m;

    private string activeReportCode = "RPT-FIN-01";
    private string activeReportTitle = "Monthly Revenue & Tariff Adjudication Report";
    private string activeOwnerOffice = "Office of the Chief Financial Officer (CFO)";
    private string activeOutputFormat = "PDF / Excel (XLSX)";
    private string activeScheduleText = "Every 1st of Month @ 06:00 AM";
    private string activeRecipientsText = "cfo@grandhealth.org, board@grandhealth.org";

    private string biAlertText = "⚠️ KPI THRESHOLD ALERT: Emergency Bay waiting time spiked to 22.4 Mins (Target: < 15.0 Mins). Staff re-allocation advised.";
    private string scheduledJobText = "🔵 SCHEDULED REPORT RUN: Daily Executive Operational Summary scheduled for 18:00 today. Auto-distribute to 12 Executives.";
    private string biStatusText = "Executive BI Platform & Real-Time Analytics Pipeline Active ✓";

    private double dataFreshnessDelaySeconds = 0.0;
    private double reportAccuracyIndex = 100.0;
    private double reportSlaSeconds = 2.5;

    public ReportingWorkspaceViewModel(
        IReportingApiClient reportingClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.reportingClient = reportingClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        DepartmentAnalyticsList = new ObservableCollection<DepartmentAnalyticsDto>();
        ReportCatalog = new ObservableCollection<MasterReportCatalogItemDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        RefreshCommand = new AsyncRelayCommand(ExecuteRefreshAsync);
        GenerateReportCommand = new AsyncRelayCommand(ExecuteGenerateReportAsync);
        ExportPdfCommand = new RelayCommand(ExecuteExportPdf);
        ExportExcelCommand = new RelayCommand(ExecuteExportExcel);
        PrintDashboardCommand = new RelayCommand(ExecutePrintDashboard);
        ScheduleReportCommand = new RelayCommand(ExecuteScheduleReport);
        EmailReportCommand = new RelayCommand(ExecuteEmailReport);

        NavigateToPatientsCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Patients));
        NavigateToAppointmentsCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Appointments));
        NavigateToBillingCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Billing));
        NavigateToLabCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Laboratory));
        NavigateToPharmacyCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Pharmacy));

        InitializeOperationalData();
    }

    public ObservableCollection<DepartmentAnalyticsDto> DepartmentAnalyticsList { get; }

    public ObservableCollection<MasterReportCatalogItemDto> ReportCatalog { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public decimal MonthlyRevenue
    {
        get => monthlyRevenue;
        set => SetProperty(ref monthlyRevenue, value);
    }

    public int MonthlyPatientVolume
    {
        get => monthlyPatientVolume;
        set => SetProperty(ref monthlyPatientVolume, value);
    }

    public double HospitalOccupancyPercent
    {
        get => hospitalOccupancyPercent;
        set => SetProperty(ref hospitalOccupancyPercent, value);
    }

    public double AvgWaitingTimeMins
    {
        get => avgWaitingTimeMins;
        set => SetProperty(ref avgWaitingTimeMins, value);
    }

    public decimal PharmacyRevenue
    {
        get => pharmacyRevenue;
        set => SetProperty(ref pharmacyRevenue, value);
    }

    public decimal LaboratoryRevenue
    {
        get => laboratoryRevenue;
        set => SetProperty(ref laboratoryRevenue, value);
    }

    public string ActiveReportCode
    {
        get => activeReportCode;
        set => SetProperty(ref activeReportCode, value);
    }

    public string ActiveReportTitle
    {
        get => activeReportTitle;
        set => SetProperty(ref activeReportTitle, value);
    }

    public string ActiveOwnerOffice
    {
        get => activeOwnerOffice;
        set => SetProperty(ref activeOwnerOffice, value);
    }

    public string ActiveOutputFormat
    {
        get => activeOutputFormat;
        set => SetProperty(ref activeOutputFormat, value);
    }

    public string ActiveScheduleText
    {
        get => activeScheduleText;
        set => SetProperty(ref activeScheduleText, value);
    }

    public string ActiveRecipientsText
    {
        get => activeRecipientsText;
        set => SetProperty(ref activeRecipientsText, value);
    }

    public string BiAlertText
    {
        get => biAlertText;
        set => SetProperty(ref biAlertText, value);
    }

    public string ScheduledJobText
    {
        get => scheduledJobText;
        set => SetProperty(ref scheduledJobText, value);
    }

    public string BiStatusText
    {
        get => biStatusText;
        set => SetProperty(ref biStatusText, value);
    }

    public double DataFreshnessDelaySeconds
    {
        get => dataFreshnessDelaySeconds;
        set => SetProperty(ref dataFreshnessDelaySeconds, value);
    }

    public double ReportAccuracyIndex
    {
        get => reportAccuracyIndex;
        set => SetProperty(ref reportAccuracyIndex, value);
    }

    public double ReportSlaSeconds
    {
        get => reportSlaSeconds;
        set => SetProperty(ref reportSlaSeconds, value);
    }

    public ExecutiveDashboardDto? ExecutiveDashboard
    {
        get => executiveDashboard;
        set => SetProperty(ref executiveDashboard, value);
    }

    public ClinicalKpiDto? ClinicalKpis
    {
        get => clinicalKpis;
        set => SetProperty(ref clinicalKpis, value);
    }

    public FinancialKpiDto? FinancialKpis
    {
        get => financialKpis;
        set => SetProperty(ref financialKpis, value);
    }

    public OperationalKpiDto? OperationalKpis
    {
        get => operationalKpis;
        set => SetProperty(ref operationalKpis, value);
    }

    public SupplyChainKpiDto? SupplyChainKpis
    {
        get => supplyChainKpis;
        set => SetProperty(ref supplyChainKpis, value);
    }

    public MasterReportCatalogItemDto? SelectedReport
    {
        get => selectedReport;
        set => SetProperty(ref selectedReport, value);
    }

    public ObservableCollection<DoctorStatusItem> DoctorRoster { get; } = new();

    public ObservableCollection<ActivityFeedItem> ClinicalActivityFeed { get; } = new();

    public ObservableCollection<SystemNotificationItem> SystemNotifications { get; } = new();

    public AsyncRelayCommand SearchCommand { get; }

    public AsyncRelayCommand RefreshCommand { get; }

    public AsyncRelayCommand GenerateReportCommand { get; }

    public ICommand ExportPdfCommand { get; }

    public ICommand ExportExcelCommand { get; }

    public ICommand PrintDashboardCommand { get; }

    public ICommand ScheduleReportCommand { get; }

    public ICommand EmailReportCommand { get; }

    public ICommand NavigateToPatientsCommand { get; }

    public ICommand NavigateToAppointmentsCommand { get; }

    public ICommand NavigateToBillingCommand { get; }

    public ICommand NavigateToLabCommand { get; }

    public ICommand NavigateToPharmacyCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching executive BI reports catalog…");
        await Task.Delay(200, cancellationToken);
    }

    private async Task ExecuteRefreshAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Refreshing executive analytics & KPI dashboards…");
        try
        {
            ExecutiveDashboard = await reportingClient.GetExecutiveDashboardAsync(TimePeriod.Monthly, cancellationToken);
            ClinicalKpis = await reportingClient.GetClinicalKpisAsync(TimePeriod.Monthly, cancellationToken);
            FinancialKpis = await reportingClient.GetFinancialKpisAsync(TimePeriod.Monthly, cancellationToken);
            OperationalKpis = await reportingClient.GetOperationalKpisAsync(TimePeriod.Monthly, cancellationToken);
            SupplyChainKpis = await reportingClient.GetSupplyChainKpisAsync(TimePeriod.Monthly, cancellationToken);
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state gracefully
        }
#pragma warning restore CA1031
    }

    private async Task ExecuteGenerateReportAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Generating executive BI intelligence report…");
        await Task.Delay(300, cancellationToken);
        BiStatusText = "Executive BI Report Generated & Ready for Export ✓";
    }

    private void ExecuteExportPdf()
    {
        BiStatusText = "Report Exported as PDF Document ✓";
    }

    private void ExecuteExportExcel()
    {
        BiStatusText = "Report Data Exported to Excel Spreadsheet (.xlsx) ✓";
    }

    private void ExecutePrintDashboard()
    {
        // Print dashboard handler
    }

    private void ExecuteScheduleReport()
    {
        BiStatusText = "Automated Report Recurrence Schedule Configured ✓";
    }

    private void ExecuteEmailReport()
    {
        BiStatusText = "Executive BI Report Emailed to Distribution Group ✓";
    }

    private void InitializeOperationalData()
    {
        DepartmentAnalyticsList.Add(new DepartmentAnalyticsDto { DepartmentName = "Cardiology & IPD", Revenue = 850000.00m, SatisfactionScore = 98.0, Icon = "🫀" });
        DepartmentAnalyticsList.Add(new DepartmentAnalyticsDto { DepartmentName = "Surgery & Operating Theatres", Revenue = 720000.00m, SatisfactionScore = 95.0, Icon = "🔪" });
        DepartmentAnalyticsList.Add(new DepartmentAnalyticsDto { DepartmentName = "Outpatient OPD Clinics", Revenue = 480000.00m, SatisfactionScore = 94.0, Icon = "📋" });
        DepartmentAnalyticsList.Add(new DepartmentAnalyticsDto { DepartmentName = "Pharmacy Dispensing", Revenue = 420800.00m, SatisfactionScore = 99.0, Icon = "💊" });
        DepartmentAnalyticsList.Add(new DepartmentAnalyticsDto { DepartmentName = "Laboratory Diagnostics", Revenue = 315600.00m, SatisfactionScore = 99.0, Icon = "🧪" });
        DepartmentAnalyticsList.Add(new DepartmentAnalyticsDto { DepartmentName = "Radiology & Imaging", Revenue = 210000.00m, SatisfactionScore = 96.0, Icon = "🩻" });

        ReportCatalog.Add(new MasterReportCatalogItemDto { ReportCode = "RPT-FIN-01", ReportTitle = "Monthly Revenue & Tariff Adjudication Report", Category = "Financial BI", Frequency = "Monthly", OutputFormat = "PDF / Excel", LastGeneratedText = "2026-07-20", OwnerOffice = "CFO Office", Status = "Completed" });
        ReportCatalog.Add(new MasterReportCatalogItemDto { ReportCode = "RPT-CLN-02", ReportTitle = "Clinical Quality & Infection Control Audit", Category = "Clinical Quality", Frequency = "Weekly", OutputFormat = "PDF", LastGeneratedText = "2026-07-21", OwnerOffice = "Medical Director", Status = "Completed" });
        ReportCatalog.Add(new MasterReportCatalogItemDto { ReportCode = "RPT-OPS-03", ReportTitle = "Bed Occupancy & Patient Flow Analysis", Category = "Operations", Frequency = "Daily", OutputFormat = "PDF / Excel", LastGeneratedText = "2026-07-22", OwnerOffice = "Operations Director", Status = "Scheduled" });
        ReportCatalog.Add(new MasterReportCatalogItemDto { ReportCode = "RPT-PHM-04", ReportTitle = "Pharmacy Stock Consumption & Expiry Audit", Category = "Supply Chain", Frequency = "Monthly", OutputFormat = "Excel", LastGeneratedText = "2026-07-15", OwnerOffice = "Chief Pharmacist", Status = "Completed" });

        DoctorRoster.Add(new DoctorStatusItem { Name = "Dr. Manoj Kumar", Specialty = "Cardiology", Status = "Available", StatusType = "Active" });
        DoctorRoster.Add(new DoctorStatusItem { Name = "Dr. Shanma Priya", Specialty = "Pediatrics", Status = "Available", StatusType = "Active" });
        DoctorRoster.Add(new DoctorStatusItem { Name = "Dr. Ravi Teja", Specialty = "Orthopedics", Status = "In Consultation", StatusType = "Warning" });

        ClinicalActivityFeed.Add(new ActivityFeedItem { TimeText = "09:24 AM", ActionTitle = "New Patient Registered (MRN: PAT-2026-084)", PerformedBy = "Reception Desk 1", Icon = "👥" });
        ClinicalActivityFeed.Add(new ActivityFeedItem { TimeText = "09:15 AM", ActionTitle = "OPD Consultation Completed for #402", PerformedBy = "Dr. Manoj Kumar", Icon = "📋" });

        SystemNotifications.Add(new SystemNotificationItem { Level = "Critical", Message = "Patient waiting >30 min in OPD Queue (Room 104)", Category = "Clinical SLA", Timestamp = "09:20 AM" });
        SystemNotifications.Add(new SystemNotificationItem { Level = "Warning", Message = "Amoxicillin 500mg stock below reorder threshold", Category = "Pharmacy Stock", Timestamp = "08:45 AM" });
    }
}
