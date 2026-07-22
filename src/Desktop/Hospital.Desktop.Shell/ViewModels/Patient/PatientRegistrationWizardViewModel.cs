using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Patient.Models;
using Hospital.Desktop.Infrastructure.Patient;
using Hospital.Desktop.Shared.Mvvm;

namespace Hospital.Desktop.Shell.ViewModels.Patient;

public sealed class PatientRegistrationWizardViewModel : ViewModelBase
{
    private readonly IPatientApiClient patientApiClient;

    private int currentStep = 1;

    // Step 1: Identity & Demographics
    private string firstName = string.Empty;
    private string lastName = string.Empty;
    private string middleName = string.Empty;
    private string gender = "MALE";
    private DateTimeOffset dateOfBirth = DateTimeOffset.Now.AddYears(-30);
    private string nationalId = string.Empty;

    // Step 2: Contact Info
    private string phone = string.Empty;
    private string email = string.Empty;
    private string streetAddress = string.Empty;
    private string city = string.Empty;
    private string postalCode = string.Empty;

    // Step 3: Emergency Contact Input
    private string emergencyName = string.Empty;
    private string emergencyRelationship = "SPOUSE";
    private string emergencyPhone = string.Empty;

    // Step 4: Insurance Input
    private string insuranceProvider = string.Empty;
    private string insurancePolicyNumber = string.Empty;
    private decimal coveragePercentage = 80;

    // Step 5: Clinical Profile
    private string bloodGroup = "O_POSITIVE";
    private string allergies = string.Empty;
    private string medicalAlerts = string.Empty;
    private string chronicConditions = string.Empty;
    private string highRiskFlags = string.Empty;
    private bool isConfidential;

    private string validationMessage = string.Empty;

    public PatientRegistrationWizardViewModel(IPatientApiClient patientApiClient)
    {
        this.patientApiClient = patientApiClient;

        EmergencyContacts = new ObservableCollection<EmergencyContactDto>();
        InsurancePolicies = new ObservableCollection<PatientInsuranceDto>();

        NextStepCommand = new RelayCommand(ExecuteNextStep);
        PreviousStepCommand = new RelayCommand(ExecutePreviousStep, () => CurrentStep > 1);
        AddEmergencyContactCommand = new RelayCommand(ExecuteAddEmergencyContact);
        AddInsurancePolicyCommand = new RelayCommand(ExecuteAddInsurancePolicy);
        SubmitRegistrationCommand = new AsyncRelayCommand(ExecuteSubmitRegistrationAsync);
    }

    public event EventHandler? RequestClose;

    public int CurrentStep
    {
        get => currentStep;
        private set
        {
            if (SetProperty(ref currentStep, value))
            {
                OnPropertyChanged(nameof(StepTitle));
                OnPropertyChanged(nameof(IsFirstStep));
                OnPropertyChanged(nameof(IsLastStep));
            }
        }
    }

    public string StepTitle => CurrentStep switch
    {
        1 => "Step 1: Patient Identity & Demographics",
        2 => "Step 2: Contact Information",
        3 => "Step 3: Emergency Contacts",
        4 => "Step 4: Insurance & Billing Coverage",
        5 => "Step 5: Clinical Alerts & Medical Profile",
        6 => "Step 6: Pre-Registration Duplicate Check & Review",
        _ => "Patient Registration Wizard"
    };

    public bool IsFirstStep => CurrentStep == 1;

    public bool IsLastStep => CurrentStep == 6;

    // Demographics
    public string FirstName
    {
        get => firstName;
        set => SetProperty(ref firstName, value);
    }

    public string LastName
    {
        get => lastName;
        set => SetProperty(ref lastName, value);
    }

    public string MiddleName
    {
        get => middleName;
        set => SetProperty(ref middleName, value);
    }

    public string Gender
    {
        get => gender;
        set => SetProperty(ref gender, value);
    }

    public DateTimeOffset DateOfBirth
    {
        get => dateOfBirth;
        set => SetProperty(ref dateOfBirth, value);
    }

    public string NationalId
    {
        get => nationalId;
        set => SetProperty(ref nationalId, value);
    }

    // Contact
    public string Phone
    {
        get => phone;
        set => SetProperty(ref phone, value);
    }

    public string Email
    {
        get => email;
        set => SetProperty(ref email, value);
    }

    public string StreetAddress
    {
        get => streetAddress;
        set => SetProperty(ref streetAddress, value);
    }

    public string City
    {
        get => city;
        set => SetProperty(ref city, value);
    }

    public string PostalCode
    {
        get => postalCode;
        set => SetProperty(ref postalCode, value);
    }

    // Emergency Contact Inputs
    public string EmergencyName
    {
        get => emergencyName;
        set => SetProperty(ref emergencyName, value);
    }

    public string EmergencyRelationship
    {
        get => emergencyRelationship;
        set => SetProperty(ref emergencyRelationship, value);
    }

    public string EmergencyPhone
    {
        get => emergencyPhone;
        set => SetProperty(ref emergencyPhone, value);
    }

    public ObservableCollection<EmergencyContactDto> EmergencyContacts { get; }

    // Insurance Inputs
    public string InsuranceProvider
    {
        get => insuranceProvider;
        set => SetProperty(ref insuranceProvider, value);
    }

    public string InsurancePolicyNumber
    {
        get => insurancePolicyNumber;
        set => SetProperty(ref insurancePolicyNumber, value);
    }

    public decimal CoveragePercentage
    {
        get => coveragePercentage;
        set => SetProperty(ref coveragePercentage, value);
    }

    public ObservableCollection<PatientInsuranceDto> InsurancePolicies { get; }

    // Clinical Profile
    public string BloodGroup
    {
        get => bloodGroup;
        set => SetProperty(ref bloodGroup, value);
    }

    public string Allergies
    {
        get => allergies;
        set => SetProperty(ref allergies, value);
    }

    public string MedicalAlerts
    {
        get => medicalAlerts;
        set => SetProperty(ref medicalAlerts, value);
    }

    public string ChronicConditions
    {
        get => chronicConditions;
        set => SetProperty(ref chronicConditions, value);
    }

    public string HighRiskFlags
    {
        get => highRiskFlags;
        set => SetProperty(ref highRiskFlags, value);
    }

    public bool IsConfidential
    {
        get => isConfidential;
        set => SetProperty(ref isConfidential, value);
    }

    public string ValidationMessage
    {
        get => validationMessage;
        set => SetProperty(ref validationMessage, value);
    }

    public ICommand NextStepCommand { get; }

    public RelayCommand PreviousStepCommand { get; }

    public ICommand AddEmergencyContactCommand { get; }

    public ICommand AddInsurancePolicyCommand { get; }

    public AsyncRelayCommand SubmitRegistrationCommand { get; }

    public bool? RegistrationResult { get; private set; }

    public PatientDto? CreatedPatient { get; private set; }

    private void ExecuteNextStep()
    {
        ValidationMessage = string.Empty;

        if (CurrentStep == 1)
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                ValidationMessage = "First Name and Last Name are required.";
                return;
            }
        }
        else if (CurrentStep == 2)
        {
            if (string.IsNullOrWhiteSpace(Phone))
            {
                ValidationMessage = "Phone Number is required for identity & notifications.";
                return;
            }
        }

        if (CurrentStep < 6)
        {
            CurrentStep++;
            PreviousStepCommand.RaiseCanExecuteChanged();
        }
    }

    private void ExecutePreviousStep()
    {
        ValidationMessage = string.Empty;
        if (CurrentStep > 1)
        {
            CurrentStep--;
            PreviousStepCommand.RaiseCanExecuteChanged();
        }
    }

    private void ExecuteAddEmergencyContact()
    {
        if (string.IsNullOrWhiteSpace(EmergencyName) || string.IsNullOrWhiteSpace(EmergencyPhone))
        {
            ValidationMessage = "Emergency Contact Name and Phone are required.";
            return;
        }

        int priority = EmergencyContacts.Count + 1;
        EmergencyContacts.Add(new EmergencyContactDto(
            Guid.NewGuid(),
            EmergencyName,
            EmergencyRelationship,
            EmergencyPhone,
            Address: null,
            Priority: priority,
            IsNextOfKin: priority == 1));

        EmergencyName = string.Empty;
        EmergencyPhone = string.Empty;
        ValidationMessage = string.Empty;
    }

    private void ExecuteAddInsurancePolicy()
    {
        if (string.IsNullOrWhiteSpace(InsuranceProvider) || string.IsNullOrWhiteSpace(InsurancePolicyNumber))
        {
            ValidationMessage = "Insurance Provider Name and Policy Number are required.";
            return;
        }

        InsurancePolicies.Add(new PatientInsuranceDto(
            Guid.NewGuid(),
            InsuranceProvider,
            InsurancePolicyNumber,
            GroupNumber: null,
            CoveragePercentage: CoveragePercentage,
            StartDate: DateTimeOffset.UtcNow,
            EndDate: DateTimeOffset.UtcNow.AddYears(1),
            IsPrimary: InsurancePolicies.Count == 0,
            Status: "ACTIVE"));

        InsuranceProvider = string.Empty;
        InsurancePolicyNumber = string.Empty;
        ValidationMessage = string.Empty;
    }

    private async Task ExecuteSubmitRegistrationAsync(CancellationToken cancellationToken)
    {
        ValidationMessage = string.Empty;

        // Perform Pre-Registration Duplicate Check
        var checkReq = new CheckDuplicateRequest(FirstName, LastName, DateOfBirth, NationalId, Phone);
        List<DuplicateMatchResult>? duplicates = await patientApiClient.CheckDuplicatesAsync(checkReq, cancellationToken);

        if (duplicates != null && duplicates.Count > 0)
        {
            var dupeVm = new DuplicateDetectionViewModel(duplicates);
            var dialog = new Views.Patient.DuplicateDetectionDialog(dupeVm);
            bool? proceed = dialog.ShowDialog();
            if (proceed != true)
            {
                ValidationMessage = "Registration cancelled by user due to duplicate match.";
                return;
            }
        }

        var req = new RegisterPatientRequest(
            FirstName,
            LastName,
            MiddleName,
            Gender,
            DateOfBirth,
            NationalId,
            Phone,
            Email,
            StreetAddress,
            City,
            PostalCode,
            BloodGroup,
            Allergies,
            MedicalAlerts,
            ChronicConditions,
            HighRiskFlags,
            EmergencyContacts.ToList(),
            InsurancePolicies.ToList(),
            IsConfidential,
            PrimaryDoctorId: null,
            FacilityId: null);

        CreatedPatient = await patientApiClient.RegisterPatientAsync(req, cancellationToken);
        if (CreatedPatient != null)
        {
            RegistrationResult = true;
            RequestClose?.Invoke(this, EventArgs.Empty);
        }
    }
}
