using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.EMR.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.EMR;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.EMR;

public sealed class IcdDiagnosisItem
{
    public required string Code { get; init; }

    public required string Description { get; init; }

    public required string Category { get; init; }
}

public sealed class PrescriptionOrderDto
{
    public required string DrugName { get; init; }

    public required string Dosage { get; init; }

    public required string Frequency { get; init; }

    public required string Duration { get; init; }

    public required string Instructions { get; init; }
}

public sealed class ClinicalAlertItem
{
    public required string Title { get; init; }

    public required string Severity { get; init; }

    public required string Category { get; init; }
}

public sealed class TimelineEventItem
{
    public required string TimeText { get; init; }

    public required string ActionTitle { get; init; }

    public required string Details { get; init; }

    public required string Icon { get; init; }
}

public sealed class ConsultationWorkspaceViewModel : ViewModelBase
{
    private readonly IEmrApiClient emrClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private ClinicalEncounterDto? selectedEncounter;

    private string activePatientName = "John Smith";
    private string activePatientMrn = "PAT-2026-000142";
    private string activePatientAgeGender = "42 Yrs | Male";
    private string activePatientBloodGroup = "🩸 O+";
    private string activePatientPhone = "📞 +1 (555) 987-6543";
    private string activePatientInsurance = "Gold Standard PPO #POL-9921";
    private string autoSaveTimestamp = "Draft Auto-Saved | 02:11 PM ✓";

    private string subjectiveNotes = "Patient complains of persistent headache and mild dizziness for the past 3 days. No fever, no shortness of breath.";
    private string objectiveNotes = "BP: 135/85 mmHg, Pulse: 74 bpm. Chest clear, S1/S2 normal. No focal neurological deficits observed.";
    private string assessmentNotes = "Primary Diagnosis: Essential (primary) hypertension [I10]. Secondary: Type 2 Diabetes Mellitus [E11.9].";
    private string planNotes = "Initiate Lisinopril 10mg QD. Order routine lipid panel and HbA1c. Follow up in 2 weeks.";

    private string bloodPressure = "135/85 mmHg";
    private string pulseRate = "74 bpm";
    private string temperature = "98.6 °F";
    private string respiratoryRate = "16 /min";
    private string weightKg = "72.5 kg";
    private string heightCm = "176.0 cm";
    private string bmi = "23.4 kg/m²";
    private string spO2 = "99%";

    public ConsultationWorkspaceViewModel(
        IEmrApiClient emrClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.emrClient = emrClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        Encounters = new ObservableCollection<ClinicalEncounterDto>();
        Diagnoses = new ObservableCollection<IcdDiagnosisItem>();
        Prescriptions = new ObservableCollection<PrescriptionOrderDto>();
        ClinicalAlerts = new ObservableCollection<ClinicalAlertItem>();
        TimelineEvents = new ObservableCollection<TimelineEventItem>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        SaveDraftCommand = new RelayCommand(ExecuteSaveDraft);
        CompleteConsultationCommand = new AsyncRelayCommand(ExecuteCompleteConsultationAsync);
        PrintPrescriptionCommand = new RelayCommand(ExecutePrintPrescription);
        SendToPharmacyCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Pharmacy));
        OrderLabCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Laboratory));
        GenerateInvoiceCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Billing));

        InitializeEmrData();
    }

    public ObservableCollection<ClinicalEncounterDto> Encounters { get; }

    public ObservableCollection<IcdDiagnosisItem> Diagnoses { get; }

    public ObservableCollection<PrescriptionOrderDto> Prescriptions { get; }

    public ObservableCollection<ClinicalAlertItem> ClinicalAlerts { get; }

    public ObservableCollection<TimelineEventItem> TimelineEvents { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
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

    public string ActivePatientPhone
    {
        get => activePatientPhone;
        set => SetProperty(ref activePatientPhone, value);
    }

    public string ActivePatientInsurance
    {
        get => activePatientInsurance;
        set => SetProperty(ref activePatientInsurance, value);
    }

    public string AutoSaveTimestamp
    {
        get => autoSaveTimestamp;
        set => SetProperty(ref autoSaveTimestamp, value);
    }

    public string SubjectiveNotes
    {
        get => subjectiveNotes;
        set => SetProperty(ref subjectiveNotes, value);
    }

    public string ObjectiveNotes
    {
        get => objectiveNotes;
        set => SetProperty(ref objectiveNotes, value);
    }

    public string AssessmentNotes
    {
        get => assessmentNotes;
        set => SetProperty(ref assessmentNotes, value);
    }

    public string PlanNotes
    {
        get => planNotes;
        set => SetProperty(ref planNotes, value);
    }

    public string BloodPressure
    {
        get => bloodPressure;
        set => SetProperty(ref bloodPressure, value);
    }

    public string PulseRate
    {
        get => pulseRate;
        set => SetProperty(ref pulseRate, value);
    }

    public string Temperature
    {
        get => temperature;
        set => SetProperty(ref temperature, value);
    }

    public string RespiratoryRate
    {
        get => respiratoryRate;
        set => SetProperty(ref respiratoryRate, value);
    }

    public string WeightKg
    {
        get => weightKg;
        set => SetProperty(ref weightKg, value);
    }

    public string HeightCm
    {
        get => heightCm;
        set => SetProperty(ref heightCm, value);
    }

    public string Bmi
    {
        get => bmi;
        set => SetProperty(ref bmi, value);
    }

    public string SpO2
    {
        get => spO2;
        set => SetProperty(ref spO2, value);
    }

    public ClinicalEncounterDto? SelectedEncounter
    {
        get => selectedEncounter;
        set => SetProperty(ref selectedEncounter, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public ICommand SaveDraftCommand { get; }

    public AsyncRelayCommand CompleteConsultationCommand { get; }

    public ICommand PrintPrescriptionCommand { get; }

    public ICommand SendToPharmacyCommand { get; }

    public ICommand OrderLabCommand { get; }

    public ICommand GenerateInvoiceCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading clinical encounters & SOAP medical records…");
        try
        {
            PagedResult<ClinicalEncounterDto>? result = await emrClient.SearchEncountersAsync(1, 50, SearchFilter, cancellationToken);
            Encounters.Clear();
            if (result?.Items != null)
            {
                foreach (ClinicalEncounterDto e in result.Items)
                {
                    Encounters.Add(e);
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

    private void ExecuteSaveDraft()
    {
        AutoSaveTimestamp = $"Draft Saved at {DateTime.Now:HH:mm:ss} ✓";
    }

    private async Task ExecuteCompleteConsultationAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Finalizing clinical encounter & digital signature…");
        await Task.Delay(300, cancellationToken);
        AutoSaveTimestamp = $"Encounter Finalized at {DateTime.Now:HH:mm:ss} ✓";
    }

    private void ExecutePrintPrescription()
    {
        // Prescription printing handler
    }

    private void InitializeEmrData()
    {
        Diagnoses.Add(new IcdDiagnosisItem { Code = "I10", Description = "Essential (primary) hypertension", Category = "Cardiovascular" });
        Diagnoses.Add(new IcdDiagnosisItem { Code = "E11.9", Description = "Type 2 diabetes mellitus without complications", Category = "Endocrine" });

        Prescriptions.Add(new PrescriptionOrderDto { DrugName = "Lisinopril 10mg", Dosage = "1 Tablet", Frequency = "Once Daily (QD)", Duration = "30 Days", Instructions = "Take in the morning with water" });
        Prescriptions.Add(new PrescriptionOrderDto { DrugName = "Metformin 500mg", Dosage = "1 Tablet", Frequency = "Twice Daily (BID)", Duration = "30 Days", Instructions = "Take with meals" });

        ClinicalAlerts.Add(new ClinicalAlertItem { Title = "Penicillin Allergy (Severe Anaphylaxis)", Severity = "Critical", Category = "Drug Allergy" });
        ClinicalAlerts.Add(new ClinicalAlertItem { Title = "Type 2 Diabetes Mellitus", Severity = "Warning", Category = "Chronic Condition" });
        ClinicalAlerts.Add(new ClinicalAlertItem { Title = "Essential Hypertension", Severity = "Warning", Category = "Chronic Condition" });

        TimelineEvents.Add(new TimelineEventItem { TimeText = "Yesterday", ActionTitle = "Lab Result Verified (CBC Complete)", Details = "Hemoglobin 14.2 g/dL, WBC 6.8", Icon = "🧪" });
        TimelineEvents.Add(new TimelineEventItem { TimeText = "09:40 AM", ActionTitle = "OPD Patient Check-In", Details = "Assigned to OPD Room 104", Icon = "🟢" });
        TimelineEvents.Add(new TimelineEventItem { TimeText = "09:45 AM", ActionTitle = "Vitals Recorded", Details = "BP 135/85, Pulse 74, Temp 98.6", Icon = "🩺" });
        TimelineEvents.Add(new TimelineEventItem { TimeText = "10:20 AM", ActionTitle = "Consultation Encounter Started", Details = "Attending Physician: Dr. Manoj Kumar", Icon = "📋" });
    }
}
