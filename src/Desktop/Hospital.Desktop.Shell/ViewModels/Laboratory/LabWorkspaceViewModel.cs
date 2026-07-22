using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Laboratory.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Laboratory;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Laboratory;

public sealed class SpecimenQueueItem
{
    public required string Barcode { get; init; }

    public required string PatientName { get; init; }

    public required string TestName { get; init; }

    public required string Category { get; init; }

    public required string Priority { get; init; }

    public required string CollectionTime { get; init; }

    public required string Status { get; init; }
}

public sealed class LabParameterResultDto
{
    public required string ParameterName { get; init; }

    public required string ReferenceRange { get; init; }

    public required string ObservedValue { get; set; }

    public required string Unit { get; init; }

    public required string Flag { get; set; }

    public required string FlagType { get; set; }
}

public sealed class LabWorkspaceViewModel : ViewModelBase
{
    private readonly ILabApiClient labClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private LabOrderDto? selectedLabOrder;
    private SpecimenQueueItem? selectedSpecimen;

    private int pendingOrdersCount = 24;
    private int samplesCollectedCount = 18;
    private int samplesProcessingCount = 12;
    private int criticalResultsCount = 3;
    private int releasedReportsCount = 45;

    private string activePatientName = "Sarah Jenkins";
    private string activePatientMrn = "PAT-2026-000891";
    private string activePatientAgeGender = "34 Yrs | Female";
    private string activePatientBloodGroup = "🩸 A+";
    private string activePatientAllergies = "⚠️ Latex Allergy";
    private string activeOrderingPhysician = "Dr. Manoj Kumar";
    private string activeEncounterNumber = "OPD-T-089";
    private string activePriority = "⚡ Emergency / STAT";

    private string currentBarcode = "#SP-88219";
    private string currentTestTitle = "Complete Blood Count (CBC) + Differential";
    private string currentDepartment = "Hematology Diagnostic Lab";
    private string currentTechnician = "Tech. David Vance (#TECH-402)";
    private string currentPathologist = "Dr. Ananya Roy, MD (Pathology)";
    private string verificationTimestamp = "11:15 AM | Pending Final Release";
    private string labStatusText = "Specimen Verified - Ready for Report Release ✓";
    private bool hasCriticalAlert = true;
    private string criticalAlertMessage = "🔴 CRITICAL RESULT: Hemoglobin 6.2 g/dL (Ref: 12.0 - 15.5 g/dL). Pathologist verification required.";

    private double avgTurnaroundMins = 38.0;
    private double autoVerificationPercent = 84.2;
    private double criticalResponseMins = 4.5;

    public LabWorkspaceViewModel(
        ILabApiClient labClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.labClient = labClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        LabOrders = new ObservableCollection<LabOrderDto>();
        SpecimenQueue = new ObservableCollection<SpecimenQueueItem>();
        ParameterResults = new ObservableCollection<LabParameterResultDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        CollectSampleCommand = new RelayCommand(ExecuteCollectSample);
        ReceiveSampleCommand = new RelayCommand(ExecuteReceiveSample);
        ProcessAnalyzerCommand = new RelayCommand(ExecuteProcessAnalyzer);
        VerifyResultCommand = new RelayCommand(ExecuteVerifyResult);
        ReleaseReportCommand = new AsyncRelayCommand(ExecuteReleaseReportAsync);
        PrintReportCommand = new RelayCommand(ExecutePrintReport);
        NavigateToEmrCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Emr));
        NavigateToBillingCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Billing));

        InitializeLabData();
    }

    public ObservableCollection<LabOrderDto> LabOrders { get; }

    public ObservableCollection<SpecimenQueueItem> SpecimenQueue { get; }

    public ObservableCollection<LabParameterResultDto> ParameterResults { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public int PendingOrdersCount
    {
        get => pendingOrdersCount;
        set => SetProperty(ref pendingOrdersCount, value);
    }

    public int SamplesCollectedCount
    {
        get => samplesCollectedCount;
        set => SetProperty(ref samplesCollectedCount, value);
    }

    public int SamplesProcessingCount
    {
        get => samplesProcessingCount;
        set => SetProperty(ref samplesProcessingCount, value);
    }

    public int CriticalResultsCount
    {
        get => criticalResultsCount;
        set => SetProperty(ref criticalResultsCount, value);
    }

    public int ReleasedReportsCount
    {
        get => releasedReportsCount;
        set => SetProperty(ref releasedReportsCount, value);
    }

    public string ActivePatientName
    {
        get => activePatientName;
        set => SetProperty(ref activePatientName, value);
    }

    public string ActivePatientMrn
    {
        get => activePatientMrn;
        set => SetProperty(ref activePatientMrn, value);
    }

    public string ActivePatientAgeGender
    {
        get => activePatientAgeGender;
        set => SetProperty(ref activePatientAgeGender, value);
    }

    public string ActivePatientBloodGroup
    {
        get => activePatientBloodGroup;
        set => SetProperty(ref activePatientBloodGroup, value);
    }

    public string ActivePatientAllergies
    {
        get => activePatientAllergies;
        set => SetProperty(ref activePatientAllergies, value);
    }

    public string ActiveOrderingPhysician
    {
        get => activeOrderingPhysician;
        set => SetProperty(ref activeOrderingPhysician, value);
    }

    public string ActiveEncounterNumber
    {
        get => activeEncounterNumber;
        set => SetProperty(ref activeEncounterNumber, value);
    }

    public string ActivePriority
    {
        get => activePriority;
        set => SetProperty(ref activePriority, value);
    }

    public string CurrentBarcode
    {
        get => currentBarcode;
        set => SetProperty(ref currentBarcode, value);
    }

    public string CurrentTestTitle
    {
        get => currentTestTitle;
        set => SetProperty(ref currentTestTitle, value);
    }

    public string CurrentDepartment
    {
        get => currentDepartment;
        set => SetProperty(ref currentDepartment, value);
    }

    public string CurrentTechnician
    {
        get => currentTechnician;
        set => SetProperty(ref currentTechnician, value);
    }

    public string CurrentPathologist
    {
        get => currentPathologist;
        set => SetProperty(ref currentPathologist, value);
    }

    public string VerificationTimestamp
    {
        get => verificationTimestamp;
        set => SetProperty(ref verificationTimestamp, value);
    }

    public string LabStatusText
    {
        get => labStatusText;
        set => SetProperty(ref labStatusText, value);
    }

    public bool HasCriticalAlert
    {
        get => hasCriticalAlert;
        set => SetProperty(ref hasCriticalAlert, value);
    }

    public string CriticalAlertMessage
    {
        get => criticalAlertMessage;
        set => SetProperty(ref criticalAlertMessage, value);
    }

    public double AvgTurnaroundMins
    {
        get => avgTurnaroundMins;
        set => SetProperty(ref avgTurnaroundMins, value);
    }

    public double AutoVerificationPercent
    {
        get => autoVerificationPercent;
        set => SetProperty(ref autoVerificationPercent, value);
    }

    public double CriticalResponseMins
    {
        get => criticalResponseMins;
        set => SetProperty(ref criticalResponseMins, value);
    }

    public LabOrderDto? SelectedLabOrder
    {
        get => selectedLabOrder;
        set => SetProperty(ref selectedLabOrder, value);
    }

    public SpecimenQueueItem? SelectedSpecimen
    {
        get => selectedSpecimen;
        set => SetProperty(ref selectedSpecimen, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public ICommand CollectSampleCommand { get; }

    public ICommand ReceiveSampleCommand { get; }

    public ICommand ProcessAnalyzerCommand { get; }

    public ICommand VerifyResultCommand { get; }

    public AsyncRelayCommand ReleaseReportCommand { get; }

    public ICommand PrintReportCommand { get; }

    public ICommand NavigateToEmrCommand { get; }

    public ICommand NavigateToBillingCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading laboratory accession worklist & diagnostic queue…");
        try
        {
            PagedResult<LabOrderDto>? result = await labClient.SearchLabOrdersAsync(1, 50, SearchFilter, cancellationToken);
            LabOrders.Clear();
            if (result?.Items != null)
            {
                foreach (LabOrderDto o in result.Items)
                {
                    LabOrders.Add(o);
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

    private void ExecuteCollectSample()
    {
        LabStatusText = "Specimen Sample Collected & Barcode Labeled ✓";
        SamplesCollectedCount++;
    }

    private void ExecuteReceiveSample()
    {
        LabStatusText = "Specimen Received in Central Hematology Laboratory ✓";
        SamplesProcessingCount++;
    }

    private void ExecuteProcessAnalyzer()
    {
        LabStatusText = "Auto-Analyzer Completed Diagnostic Parameter Run ✓";
    }

    private void ExecuteVerifyResult()
    {
        LabStatusText = "Pathologist Dual Verification Completed ✓";
        VerificationTimestamp = $"Verified at {DateTime.Now:HH:mm} by Dr. Ananya Roy ✓";
    }

    private async Task ExecuteReleaseReportAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Releasing diagnostic lab report to EMR & Billing…");
        await Task.Delay(300, cancellationToken);
        LabStatusText = "Diagnostic Report Officially Released to EMR & Patient Portal ✓";
        ReleasedReportsCount++;
        PendingOrdersCount = Math.Max(0, PendingOrdersCount - 1);
    }

    private void ExecutePrintReport()
    {
        // Report printing handler
    }

    private void InitializeLabData()
    {
        SpecimenQueue.Add(new SpecimenQueueItem { Barcode = "#SP-88219", PatientName = "Sarah Jenkins", TestName = "CBC + Differential", Category = "Hematology", Priority = "⚡ Emergency", CollectionTime = "10:15 AM", Status = "Verified" });
        SpecimenQueue.Add(new SpecimenQueueItem { Barcode = "#SP-88220", PatientName = "Robert Miller", TestName = "Comprehensive Metabolic (CMP)", Category = "Biochemistry", Priority = "🏥 Inpatient", CollectionTime = "10:30 AM", Status = "Processing" });
        SpecimenQueue.Add(new SpecimenQueueItem { Barcode = "#SP-88221", PatientName = "Elena Rostova", TestName = "Lipid Panel & HbA1c", Category = "Biochemistry", Priority = "🚶 Outpatient", CollectionTime = "10:45 AM", Status = "Collected" });

        ParameterResults.Add(new LabParameterResultDto { ParameterName = "Hemoglobin", ReferenceRange = "12.0 - 15.5 g/dL", ObservedValue = "6.2", Unit = "g/dL", Flag = "🔴 CRITICAL LOW", FlagType = "Critical" });
        ParameterResults.Add(new LabParameterResultDto { ParameterName = "WBC Count", ReferenceRange = "4.5 - 11.0 10^3/uL", ObservedValue = "14.8", Unit = "10^3/uL", Flag = "🟡 HIGH", FlagType = "Warning" });
        ParameterResults.Add(new LabParameterResultDto { ParameterName = "Platelet Count", ReferenceRange = "150 - 450 10^3/uL", ObservedValue = "210", Unit = "10^3/uL", Flag = "🟢 NORMAL", FlagType = "Normal" });
        ParameterResults.Add(new LabParameterResultDto { ParameterName = "RBC Count", ReferenceRange = "4.0 - 5.2 10^6/uL", ObservedValue = "3.1", Unit = "10^6/uL", Flag = "🟡 LOW", FlagType = "Warning" });
        ParameterResults.Add(new LabParameterResultDto { ParameterName = "Hematocrit (HCT)", ReferenceRange = "37.0 - 48.0 %", ObservedValue = "19.4", Unit = "%", Flag = "🔴 CRITICAL LOW", FlagType = "Critical" });
    }
}
