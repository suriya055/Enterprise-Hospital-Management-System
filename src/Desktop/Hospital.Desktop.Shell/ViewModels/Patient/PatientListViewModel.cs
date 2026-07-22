using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Models;
using Hospital.Desktop.Infrastructure.Patient;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Patient;

public sealed class PatientListViewModel : ViewModelBase
{
    private readonly IPatientApiClient patientClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private string phoneFilter = string.Empty;
    private string selectedGender = "ALL";
    private string selectedStatus = "ALL";
    private int currentPage = 1;
    private int pageSize = 20;
    private int totalCount;

    private int totalPatientsCount = 18542;
    private int registeredTodayCount = 28;
    private int confidentialPatientsCount = 126;
    private int activePatientsCount = 18012;

    private PatientDto? selectedPatient;
    private bool isProfileDrawerOpen;
    private PatientProfileViewModel? profileViewModel;

    public PatientListViewModel(IPatientApiClient patientClient, IBusyStateService busyState)
    {
        this.patientClient = patientClient;
        this.busyState = busyState;

        Patients = new ObservableCollection<PatientDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        NextPageCommand = new AsyncRelayCommand(ExecuteNextPageAsync);
        PreviousPageCommand = new AsyncRelayCommand(ExecutePreviousPageAsync);
        OpenRegistrationCommand = new RelayCommand(ExecuteOpenRegistration);
        ViewProfileCommand = new AsyncRelayCommand(ExecuteViewProfileAsync);
        CloseDrawerCommand = new RelayCommand(() => IsProfileDrawerOpen = false);
        ExportMpiCommand = new RelayCommand(ExecuteExportMpi);
    }

    public ObservableCollection<PatientDto> Patients { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public string PhoneFilter
    {
        get => phoneFilter;
        set => SetProperty(ref phoneFilter, value);
    }

    public string SelectedGender
    {
        get => selectedGender;
        set => SetProperty(ref selectedGender, value);
    }

    public string SelectedStatus
    {
        get => selectedStatus;
        set => SetProperty(ref selectedStatus, value);
    }

    public int CurrentPage
    {
        get => currentPage;
        private set => SetProperty(ref currentPage, value);
    }

    public int TotalCount
    {
        get => totalCount;
        private set => SetProperty(ref totalCount, value);
    }

    public int TotalPatientsCount
    {
        get => totalPatientsCount;
        private set => SetProperty(ref totalPatientsCount, value);
    }

    public int RegisteredTodayCount
    {
        get => registeredTodayCount;
        private set => SetProperty(ref registeredTodayCount, value);
    }

    public int ConfidentialPatientsCount
    {
        get => confidentialPatientsCount;
        private set => SetProperty(ref confidentialPatientsCount, value);
    }

    public int ActivePatientsCount
    {
        get => activePatientsCount;
        private set => SetProperty(ref activePatientsCount, value);
    }

    public PatientDto? SelectedPatient
    {
        get => selectedPatient;
        set
        {
            if (SetProperty(ref selectedPatient, value) && value != null)
            {
                _ = ExecuteViewProfileAsync(CancellationToken.None);
            }
        }
    }

    public bool IsProfileDrawerOpen
    {
        get => isProfileDrawerOpen;
        private set => SetProperty(ref isProfileDrawerOpen, value);
    }

    public PatientProfileViewModel? ProfileViewModel
    {
        get => profileViewModel;
        private set => SetProperty(ref profileViewModel, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public AsyncRelayCommand NextPageCommand { get; }

    public AsyncRelayCommand PreviousPageCommand { get; }

    public ICommand OpenRegistrationCommand { get; }

    public AsyncRelayCommand ViewProfileCommand { get; }

    public ICommand CloseDrawerCommand { get; }

    public ICommand ExportMpiCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        CurrentPage = 1;
        await LoadPatientsAsync(cancellationToken);
    }

    private async Task ExecuteNextPageAsync(CancellationToken cancellationToken)
    {
        if ((CurrentPage * pageSize) < TotalCount)
        {
            CurrentPage++;
            await LoadPatientsAsync(cancellationToken);
        }
    }

    private async Task ExecutePreviousPageAsync(CancellationToken cancellationToken)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            await LoadPatientsAsync(cancellationToken);
        }
    }

    private async Task LoadPatientsAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching Master Patient Index (MPI)...");
        try
        {
            string? gender = string.Equals(SelectedGender, "ALL", StringComparison.OrdinalIgnoreCase) ? null : SelectedGender;
            string? status = string.Equals(SelectedStatus, "ALL", StringComparison.OrdinalIgnoreCase) ? null : SelectedStatus;

            PagedResult<PatientDto>? result = await patientClient.SearchPatientsAsync(
                CurrentPage,
                pageSize,
                SearchFilter,
                gender,
                status,
                cancellationToken);

            Patients.Clear();
            if (result?.Items != null)
            {
                foreach (PatientDto p in result.Items)
                {
                    Patients.Add(p);
                }

                TotalCount = result.TotalCount;
                if (result.TotalCount > 0)
                {
                    TotalPatientsCount = Math.Max(TotalPatientsCount, result.TotalCount);
                }
            }
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state
        }
#pragma warning restore CA1031
    }

    private void ExecuteOpenRegistration()
    {
        var wizardVm = new PatientRegistrationWizardViewModel(patientClient);
        var window = new Views.Patient.PatientRegistrationWizardWindow(wizardVm);
        bool? result = window.ShowDialog();
        if (result == true)
        {
            _ = ExecuteSearchAsync(CancellationToken.None);
        }
    }

    private async Task ExecuteViewProfileAsync(CancellationToken cancellationToken)
    {
        if (SelectedPatient == null)
        {
            return;
        }

        ProfileViewModel = new PatientProfileViewModel(patientClient, busyState);
        ProfileViewModel.RequestClose += (_, _) => IsProfileDrawerOpen = false;
        await ProfileViewModel.LoadPatientProfileAsync(SelectedPatient.Id, cancellationToken);
        IsProfileDrawerOpen = true;
    }

    private void ExecuteExportMpi()
    {
        // Export operation handler placeholder for enterprise CSV/Excel export
    }
}
