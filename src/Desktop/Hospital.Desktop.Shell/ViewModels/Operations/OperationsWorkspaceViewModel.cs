using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Operations;

public sealed class WardOccupancyItemDto
{
    public required string WardName { get; init; }

    public required int OccupiedBeds { get; init; }

    public required int TotalBeds { get; init; }

    public required double OccupancyPercent { get; init; }

    public required string Icon { get; init; }
}

public sealed class BedStatusItemDto
{
    public required string BedNumber { get; init; }

    public required string WardName { get; init; }

    public required string RoomNumber { get; init; }

    public required string PatientName { get; init; }

    public required string PhysicianName { get; init; }

    public required string AdmissionDateText { get; init; }

    public required string ExpectedDischargeText { get; init; }

    public required string IsolationStatus { get; init; }

    public required string Status { get; init; }
}

public sealed class PatientTransferItemDto
{
    public required string TransferId { get; init; }

    public required string PatientName { get; init; }

    public required string SourceWard { get; init; }

    public required string DestinationWard { get; init; }

    public required string Priority { get; init; }

    public required string TransportStatus { get; init; }
}

public sealed class OperationsWorkspaceViewModel : ViewModelBase
{
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private BedStatusItemDto? selectedBed;

    private int totalBedsCount = 240;
    private int availableBedsCount = 38;
    private int occupiedBedsCount = 182;
    private int cleaningRequiredCount = 12;
    private int emergencyCapacityCount = 8;
    private double hospitalOccupancyPercent = 88.5;

    private string activeBedNumber = "ICU-Bed-04";
    private string activeWardName = "Intensive Care Unit (ICU)";
    private string activeRoomNumber = "ICU-402";
    private string activePatientName = "Michael Chang";
    private string activePhysicianName = "Dr. Sarah Connor";
    private string activeAdmissionDate = "2026-07-21 (Day 2)";
    private string activeIsolationStatus = "Negative Pressure Isolation ✓";
    private string activeCleaningStatus = "Terminal Disinfection Verified ✓";

    private string housekeepingAlertText = "⚠️ HOUSEKEEPING ALERT: Room B-402 (ICU Isolation) requires terminal disinfection before next admission.";
    private string maintenanceNoticeText = "🔵 BIOMEDICAL NOTICE: OT-02 Surgical Lamp & Ventilator annual calibration scheduled for 14:00 today.";
    private string operationsStatusText = "Hospital Bed Management Board & Capacity Command Center Active ✓";

    private double realTimeOccupancyPercent = 88.5;
    private double avgBedTurnoverMins = 42.0;
    private double housekeepingReadinessPercent = 94.2;

    public OperationsWorkspaceViewModel(
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.busyState = busyState;
        this.navigationService = navigationService;

        WardOccupancyList = new ObservableCollection<WardOccupancyItemDto>();
        BedBoard = new ObservableCollection<BedStatusItemDto>();
        TransferQueue = new ObservableCollection<PatientTransferItemDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        AssignBedCommand = new AsyncRelayCommand(ExecuteAssignBedAsync);
        TransferPatientCommand = new RelayCommand(ExecuteTransferPatient);
        ReleaseBedCommand = new RelayCommand(ExecuteReleaseBed);
        MarkCleanCommand = new RelayCommand(ExecuteMarkClean);
        CreateMaintenanceCommand = new RelayCommand(ExecuteCreateMaintenance);
        EmergencyAllocationCommand = new RelayCommand(ExecuteEmergencyAllocation);
        PrintOccupancyCommand = new RelayCommand(ExecutePrintOccupancy);

        InitializeOperationsData();
    }

    public ObservableCollection<WardOccupancyItemDto> WardOccupancyList { get; }

    public ObservableCollection<BedStatusItemDto> BedBoard { get; }

    public ObservableCollection<PatientTransferItemDto> TransferQueue { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public int TotalBedsCount
    {
        get => totalBedsCount;
        set => SetProperty(ref totalBedsCount, value);
    }

    public int AvailableBedsCount
    {
        get => availableBedsCount;
        set => SetProperty(ref availableBedsCount, value);
    }

    public int OccupiedBedsCount
    {
        get => occupiedBedsCount;
        set => SetProperty(ref occupiedBedsCount, value);
    }

    public int CleaningRequiredCount
    {
        get => cleaningRequiredCount;
        set => SetProperty(ref cleaningRequiredCount, value);
    }

    public int EmergencyCapacityCount
    {
        get => emergencyCapacityCount;
        set => SetProperty(ref emergencyCapacityCount, value);
    }

    public double HospitalOccupancyPercent
    {
        get => hospitalOccupancyPercent;
        set => SetProperty(ref hospitalOccupancyPercent, value);
    }

    public string ActiveBedNumber
    {
        get => activeBedNumber;
        set => SetProperty(ref activeBedNumber, value);
    }

    public string ActiveWardName
    {
        get => activeWardName;
        set => SetProperty(ref activeWardName, value);
    }

    public string ActiveRoomNumber
    {
        get => activeRoomNumber;
        set => SetProperty(ref activeRoomNumber, value);
    }

    public string ActivePatientName
    {
        get => activePatientName;
        set => SetProperty(ref activePatientName, value);
    }

    public string ActivePhysicianName
    {
        get => activePhysicianName;
        set => SetProperty(ref activePhysicianName, value);
    }

    public string ActiveAdmissionDate
    {
        get => activeAdmissionDate;
        set => SetProperty(ref activeAdmissionDate, value);
    }

    public string ActiveIsolationStatus
    {
        get => activeIsolationStatus;
        set => SetProperty(ref activeIsolationStatus, value);
    }

    public string ActiveCleaningStatus
    {
        get => activeCleaningStatus;
        set => SetProperty(ref activeCleaningStatus, value);
    }

    public string HousekeepingAlertText
    {
        get => housekeepingAlertText;
        set => SetProperty(ref housekeepingAlertText, value);
    }

    public string MaintenanceNoticeText
    {
        get => maintenanceNoticeText;
        set => SetProperty(ref maintenanceNoticeText, value);
    }

    public string OperationsStatusText
    {
        get => operationsStatusText;
        set => SetProperty(ref operationsStatusText, value);
    }

    public double RealTimeOccupancyPercent
    {
        get => realTimeOccupancyPercent;
        set => SetProperty(ref realTimeOccupancyPercent, value);
    }

    public double AvgBedTurnoverMins
    {
        get => avgBedTurnoverMins;
        set => SetProperty(ref avgBedTurnoverMins, value);
    }

    public double HousekeepingReadinessPercent
    {
        get => housekeepingReadinessPercent;
        set => SetProperty(ref housekeepingReadinessPercent, value);
    }

    public BedStatusItemDto? SelectedBed
    {
        get => selectedBed;
        set => SetProperty(ref selectedBed, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public AsyncRelayCommand AssignBedCommand { get; }

    public ICommand TransferPatientCommand { get; }

    public ICommand ReleaseBedCommand { get; }

    public ICommand MarkCleanCommand { get; }

    public ICommand CreateMaintenanceCommand { get; }

    public ICommand EmergencyAllocationCommand { get; }

    public ICommand PrintOccupancyCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching hospital bed board & capacity roster…");
        await Task.Delay(200, cancellationToken);
    }

    private async Task ExecuteAssignBedAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Assigning inpatient bed to patient…");
        await Task.Delay(300, cancellationToken);
        OperationsStatusText = "Inpatient Bed Assigned & Patient Flow Logged ✓";
        AvailableBedsCount = Math.Max(0, AvailableBedsCount - 1);
        OccupiedBedsCount++;
    }

    private void ExecuteTransferPatient()
    {
        OperationsStatusText = "Patient Inter-Ward Transfer Initiated ✓";
    }

    private void ExecuteReleaseBed()
    {
        OperationsStatusText = "Bed Discharged & Sent to Housekeeping Queue ✓";
        OccupiedBedsCount = Math.Max(0, OccupiedBedsCount - 1);
        CleaningRequiredCount++;
    }

    private void ExecuteMarkClean()
    {
        OperationsStatusText = "Room Disinfection Complete — Bed Available for Admission ✓";
        CleaningRequiredCount = Math.Max(0, CleaningRequiredCount - 1);
        AvailableBedsCount++;
    }

    private void ExecuteCreateMaintenance()
    {
        OperationsStatusText = "Biomedical Engineering Maintenance Work Order Issued ✓";
    }

    private void ExecuteEmergencyAllocation()
    {
        OperationsStatusText = "Emergency Surge Bed Capacity Protocol Triggered ✓";
    }

    private void ExecutePrintOccupancy()
    {
        // Print report handler
    }

    private void InitializeOperationsData()
    {
        WardOccupancyList.Add(new WardOccupancyItemDto { WardName = "Intensive Care Unit (ICU)", OccupiedBeds = 30, TotalBeds = 32, OccupancyPercent = 93.8, Icon = "🫀" });
        WardOccupancyList.Add(new WardOccupancyItemDto { WardName = "General Medical Ward", OccupiedBeds = 110, TotalBeds = 120, OccupancyPercent = 91.7, Icon = "🛏" });
        WardOccupancyList.Add(new WardOccupancyItemDto { WardName = "Private Executive Suites", OccupiedBeds = 45, TotalBeds = 50, OccupancyPercent = 90.0, Icon = "🛋" });
        WardOccupancyList.Add(new WardOccupancyItemDto { WardName = "Operating Theatres", OccupiedBeds = 6, TotalBeds = 8, OccupancyPercent = 75.0, Icon = "🔪" });
        WardOccupancyList.Add(new WardOccupancyItemDto { WardName = "Emergency Trauma Bay", OccupiedBeds = 18, TotalBeds = 20, OccupancyPercent = 90.0, Icon = "🚑" });

        BedBoard.Add(new BedStatusItemDto { BedNumber = "ICU-Bed-04", WardName = "Intensive Care Unit", RoomNumber = "ICU-402", PatientName = "Michael Chang", PhysicianName = "Dr. Sarah Connor", AdmissionDateText = "2026-07-21", ExpectedDischargeText = "2026-07-25", IsolationStatus = "Neg-Pressure ✓", Status = "Occupied" });
        BedBoard.Add(new BedStatusItemDto { BedNumber = "GEN-Bed-12", WardName = "General Ward", RoomNumber = "GEN-208", PatientName = "David Miller", PhysicianName = "Dr. Manoj Kumar", AdmissionDateText = "2026-07-19", ExpectedDischargeText = "2026-07-23", IsolationStatus = "Standard", Status = "Occupied" });
        BedBoard.Add(new BedStatusItemDto { BedNumber = "GEN-Bed-14", WardName = "General Ward", RoomNumber = "GEN-209", PatientName = "None (Available)", PhysicianName = "N/A", AdmissionDateText = "N/A", ExpectedDischargeText = "N/A", IsolationStatus = "Standard", Status = "Available" });
        BedBoard.Add(new BedStatusItemDto { BedNumber = "PVT-Suite-02", WardName = "Private Suites", RoomNumber = "PVT-102", PatientName = "Sarah Jenkins", PhysicianName = "Dr. Manoj Kumar", AdmissionDateText = "2026-07-20", ExpectedDischargeText = "2026-07-24", IsolationStatus = "Standard", Status = "Cleaning Required" });

        TransferQueue.Add(new PatientTransferItemDto { TransferId = "#TR-881", PatientName = "David Miller", SourceWard = "Emergency Bay", DestinationWard = "Intensive Care", Priority = "⚡ High", TransportStatus = "En Route" });
        TransferQueue.Add(new PatientTransferItemDto { TransferId = "#TR-882", PatientName = "Sarah Jenkins", SourceWard = "General Ward", DestinationWard = "Private Suite", Priority = "Normal", TransportStatus = "Scheduled" });
    }
}
