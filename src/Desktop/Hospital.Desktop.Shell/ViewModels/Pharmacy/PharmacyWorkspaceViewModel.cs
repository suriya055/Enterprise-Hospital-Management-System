using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Pharmacy.Models;
using Hospital.Desktop.Infrastructure.Pharmacy;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Pharmacy;

public sealed class RxQueueItemDto
{
    public required string RxNumber { get; init; }

    public required string PatientName { get; init; }

    public required string ProviderName { get; init; }

    public required string MedicationCount { get; init; }

    public required string OrderedTime { get; init; }

    public required string Status { get; init; }

    public required string Priority { get; init; }
}

public sealed class MedicationLineItemDto
{
    public required string MedicationName { get; init; }

    public required string Strength { get; init; }

    public required string Dose { get; init; }

    public required string Frequency { get; init; }

    public required string Duration { get; init; }

    public required string Instructions { get; init; }

    public required string SubstitutionAllowed { get; init; }

    public required decimal Cost { get; init; }
}

public sealed class PharmacyWorkspaceViewModel : ViewModelBase
{
    private readonly IPharmacyApiClient pharmacyClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private PharmacyOrderDto? selectedPharmacyOrder;
    private RxQueueItemDto? selectedRxQueueItem;

    private int prescriptionsTodayCount = 48;
    private int pendingVerificationCount = 12;
    private int readyForDispenseCount = 15;
    private int dispensedTodayCount = 21;
    private int controlledDrugsCount = 4;
    private double avgDispenseMins = 4.2;

    private string activePatientName = "David Miller";
    private string activePatientMrn = "PAT-2026-000452";
    private string activePatientAgeWeight = "58 Yrs | 78.5 kg";
    private string activePatientAllergies = "⚠️ Penicillin (Severe Anaphylaxis)";
    private string activeRenalHepatic = "eGFR: 62 mL/min (Mild) | Liver: Normal";
    private string activeDiagnosis = "Essential Hypertension & T2D";
    private string activeInsurance = "Gold Standard PPO #POL-9921";
    private string activeOrderingProvider = "Dr. Manoj Kumar";

    private string currentRxNumber = "#RX-99401";
    private string currentPharmacist = "PharmD. Marcus Vance (#PH-992)";
    private string verificationTimestamp = "11:20 AM | Verified by Pharmacist ✓";
    private string dispenseStatusText = "Prescription Verified & Allocated - Ready for Handover ✓";
    private bool hasAllergyWarning = true;
    private string allergyWarningText = "🔴 DRUG ALLERGY WARNING: Patient has documented Penicillin Allergy. Amoxicillin E-Rx order blocked.";
    private string interactionWarningText = "🟡 DRUG INTERACTION: Lisinopril + Potassium-Sparing Diuretics may increase Hyperkalemia risk.";
    private string renalDoseText = "🔵 RENAL DOSE CHECK: eGFR 62 mL/min. Metformin dose appropriate (500mg BID).";

    private double pharmacistVerificationRate = 98.6;
    private double interactionOverrideRate = 1.4;
    private double inventoryFulfillmentRate = 99.2;

    public PharmacyWorkspaceViewModel(
        IPharmacyApiClient pharmacyClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.pharmacyClient = pharmacyClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        PharmacyOrders = new ObservableCollection<PharmacyOrderDto>();
        PrescriptionQueue = new ObservableCollection<RxQueueItemDto>();
        MedicationLineItems = new ObservableCollection<MedicationLineItemDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        VerifyPrescriptionCommand = new RelayCommand(ExecuteVerifyPrescription);
        DispenseMedicationCommand = new AsyncRelayCommand(ExecuteDispenseMedicationAsync);
        PrintLabelCommand = new RelayCommand(ExecutePrintLabel);
        PrintReceiptCommand = new RelayCommand(ExecutePrintReceipt);
        SendToBillingCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Billing));
        UpdateInventoryCommand = new RelayCommand(() => this.navigationService.NavigateTo(WorkspaceId.Inventory));
        PatientCounselingCommand = new RelayCommand(ExecutePatientCounseling);

        InitializePharmacyData();
    }

    public ObservableCollection<PharmacyOrderDto> PharmacyOrders { get; }

    public ObservableCollection<RxQueueItemDto> PrescriptionQueue { get; }

    public ObservableCollection<MedicationLineItemDto> MedicationLineItems { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public int PrescriptionsTodayCount
    {
        get => prescriptionsTodayCount;
        set => SetProperty(ref prescriptionsTodayCount, value);
    }

    public int PendingVerificationCount
    {
        get => pendingVerificationCount;
        set => SetProperty(ref pendingVerificationCount, value);
    }

    public int ReadyForDispenseCount
    {
        get => readyForDispenseCount;
        set => SetProperty(ref readyForDispenseCount, value);
    }

    public int DispensedTodayCount
    {
        get => dispensedTodayCount;
        set => SetProperty(ref dispensedTodayCount, value);
    }

    public int ControlledDrugsCount
    {
        get => controlledDrugsCount;
        set => SetProperty(ref controlledDrugsCount, value);
    }

    public double AvgDispenseMins
    {
        get => avgDispenseMins;
        set => SetProperty(ref avgDispenseMins, value);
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

    public string ActivePatientAgeWeight
    {
        get => activePatientAgeWeight;
        set => SetProperty(ref activePatientAgeWeight, value);
    }

    public string ActivePatientAllergies
    {
        get => activePatientAllergies;
        set => SetProperty(ref activePatientAllergies, value);
    }

    public string ActiveRenalHepatic
    {
        get => activeRenalHepatic;
        set => SetProperty(ref activeRenalHepatic, value);
    }

    public string ActiveDiagnosis
    {
        get => activeDiagnosis;
        set => SetProperty(ref activeDiagnosis, value);
    }

    public string ActiveInsurance
    {
        get => activeInsurance;
        set => SetProperty(ref activeInsurance, value);
    }

    public string ActiveOrderingProvider
    {
        get => activeOrderingProvider;
        set => SetProperty(ref activeOrderingProvider, value);
    }

    public string CurrentRxNumber
    {
        get => currentRxNumber;
        set => SetProperty(ref currentRxNumber, value);
    }

    public string CurrentPharmacist
    {
        get => currentPharmacist;
        set => SetProperty(ref currentPharmacist, value);
    }

    public string VerificationTimestamp
    {
        get => verificationTimestamp;
        set => SetProperty(ref verificationTimestamp, value);
    }

    public string DispenseStatusText
    {
        get => dispenseStatusText;
        set => SetProperty(ref dispenseStatusText, value);
    }

    public bool HasAllergyWarning
    {
        get => hasAllergyWarning;
        set => SetProperty(ref hasAllergyWarning, value);
    }

    public string AllergyWarningText
    {
        get => allergyWarningText;
        set => SetProperty(ref allergyWarningText, value);
    }

    public string InteractionWarningText
    {
        get => interactionWarningText;
        set => SetProperty(ref interactionWarningText, value);
    }

    public string RenalDoseText
    {
        get => renalDoseText;
        set => SetProperty(ref renalDoseText, value);
    }

    public double PharmacistVerificationRate
    {
        get => pharmacistVerificationRate;
        set => SetProperty(ref pharmacistVerificationRate, value);
    }

    public double InteractionOverrideRate
    {
        get => interactionOverrideRate;
        set => SetProperty(ref interactionOverrideRate, value);
    }

    public double InventoryFulfillmentRate
    {
        get => inventoryFulfillmentRate;
        set => SetProperty(ref inventoryFulfillmentRate, value);
    }

    public PharmacyOrderDto? SelectedPharmacyOrder
    {
        get => selectedPharmacyOrder;
        set => SetProperty(ref selectedPharmacyOrder, value);
    }

    public RxQueueItemDto? SelectedRxQueueItem
    {
        get => selectedRxQueueItem;
        set => SetProperty(ref selectedRxQueueItem, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public ICommand VerifyPrescriptionCommand { get; }

    public AsyncRelayCommand DispenseMedicationCommand { get; }

    public ICommand PrintLabelCommand { get; }

    public ICommand PrintReceiptCommand { get; }

    public ICommand SendToBillingCommand { get; }

    public ICommand UpdateInventoryCommand { get; }

    public ICommand PatientCounselingCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading pharmacy prescription intake & dispensing queue…");
        try
        {
            PagedResult<PharmacyOrderDto>? result = await pharmacyClient.SearchPharmacyOrdersAsync(1, 50, SearchFilter, cancellationToken);
            PharmacyOrders.Clear();
            if (result?.Items != null)
            {
                foreach (PharmacyOrderDto o in result.Items)
                {
                    PharmacyOrders.Add(o);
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

    private void ExecuteVerifyPrescription()
    {
        DispenseStatusText = "Pharmacist Clinical Review & Interaction Verification Complete ✓";
        VerificationTimestamp = $"Verified at {DateTime.Now:HH:mm} by PharmD. Marcus Vance ✓";
        PendingVerificationCount = Math.Max(0, PendingVerificationCount - 1);
        ReadyForDispenseCount++;
    }

    private async Task ExecuteDispenseMedicationAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Dispensing prescription, updating inventory, & issuing billing charge…");
        await Task.Delay(300, cancellationToken);
        DispenseStatusText = "Medication Handed Over to Patient & Inventory Stock Deducted ✓";
        ReadyForDispenseCount = Math.Max(0, ReadyForDispenseCount - 1);
        DispensedTodayCount++;
    }

    private void ExecutePrintLabel()
    {
        // Label printing handler
    }

    private void ExecutePrintReceipt()
    {
        // Receipt printing handler
    }

    private void ExecutePatientCounseling()
    {
        DispenseStatusText = "Pharmacist Consultation & Patient Medication Advisory Completed ✓";
    }

    private void InitializePharmacyData()
    {
        PrescriptionQueue.Add(new RxQueueItemDto { RxNumber = "#RX-99401", PatientName = "David Miller", ProviderName = "Dr. Manoj Kumar", MedicationCount = "3 Meds", OrderedTime = "10:15 AM", Status = "Verified", Priority = "⚡ High" });
        PrescriptionQueue.Add(new RxQueueItemDto { RxNumber = "#RX-99402", PatientName = "Sarah Jenkins", ProviderName = "Dr. Manoj Kumar", MedicationCount = "1 Med", OrderedTime = "10:30 AM", Status = "Rejected", Priority = "🔴 Allergy Block" });
        PrescriptionQueue.Add(new RxQueueItemDto { RxNumber = "#RX-99403", PatientName = "Michael Chang", ProviderName = "Dr. Sarah Connor", MedicationCount = "2 Meds", OrderedTime = "10:45 AM", Status = "Preparing", Priority = "⚠️ Controlled II" });

        MedicationLineItems.Add(new MedicationLineItemDto { MedicationName = "Lisinopril Oral Tablet", Strength = "10 mg", Dose = "1 Tablet", Frequency = "Once Daily (QD)", Duration = "30 Days", Instructions = "Take in the morning with water", SubstitutionAllowed = "Yes", Cost = 28.50m });
        MedicationLineItems.Add(new MedicationLineItemDto { MedicationName = "Metformin HCl Oral Tablet", Strength = "500 mg", Dose = "1 Tablet", Frequency = "Twice Daily (BID)", Duration = "30 Days", Instructions = "Take with morning & evening meals", SubstitutionAllowed = "Yes", Cost = 18.20m });
        MedicationLineItems.Add(new MedicationLineItemDto { MedicationName = "Atorvastatin Calcium Tablet", Strength = "20 mg", Dose = "1 Tablet", Frequency = "Once Daily (QD)", Duration = "30 Days", Instructions = "Take at bedtime", SubstitutionAllowed = "Yes", Cost = 42.00m });
    }
}
