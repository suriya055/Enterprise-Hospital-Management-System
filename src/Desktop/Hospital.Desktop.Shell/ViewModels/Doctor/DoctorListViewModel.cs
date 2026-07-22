using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Doctor.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Doctor;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Doctor;

public sealed class DoctorListViewModel : ViewModelBase
{
    private readonly IDoctorApiClient doctorClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private string selectedSpecialty = "ALL SPECIALTIES";
    private string selectedDepartment = "ALL DEPARTMENTS";
    private string selectedAvailability = "ALL STATUSES";

    private int totalProvidersCount = 42;
    private int availableTodayCount = 31;
    private int onLeaveCount = 4;
    private decimal averageConsultationFee = 750.00m;

    private DoctorProfileDto? selectedDoctor;
    private bool isProfileDrawerOpen;

    public DoctorListViewModel(
        IDoctorApiClient doctorClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.doctorClient = doctorClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        Doctors = new ObservableCollection<DoctorProfileDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        BookAppointmentCommand = new RelayCommand(ExecuteBookAppointment);
        CloseDrawerCommand = new RelayCommand(() => IsProfileDrawerOpen = false);
        ExportDirectoryCommand = new RelayCommand(ExecuteExportDirectory);
    }

    public ObservableCollection<DoctorProfileDto> Doctors { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public string SelectedSpecialty
    {
        get => selectedSpecialty;
        set => SetProperty(ref selectedSpecialty, value);
    }

    public string SelectedDepartment
    {
        get => selectedDepartment;
        set => SetProperty(ref selectedDepartment, value);
    }

    public string SelectedAvailability
    {
        get => selectedAvailability;
        set => SetProperty(ref selectedAvailability, value);
    }

    public int TotalProvidersCount
    {
        get => totalProvidersCount;
        private set => SetProperty(ref totalProvidersCount, value);
    }

    public int AvailableTodayCount
    {
        get => availableTodayCount;
        private set => SetProperty(ref availableTodayCount, value);
    }

    public int OnLeaveCount
    {
        get => onLeaveCount;
        private set => SetProperty(ref onLeaveCount, value);
    }

    public decimal AverageConsultationFee
    {
        get => averageConsultationFee;
        private set => SetProperty(ref averageConsultationFee, value);
    }

    public DoctorProfileDto? SelectedDoctor
    {
        get => selectedDoctor;
        set
        {
            if (SetProperty(ref selectedDoctor, value) && value != null)
            {
                IsProfileDrawerOpen = true;
            }
        }
    }

    public bool IsProfileDrawerOpen
    {
        get => isProfileDrawerOpen;
        private set => SetProperty(ref isProfileDrawerOpen, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public ICommand BookAppointmentCommand { get; }

    public ICommand CloseDrawerCommand { get; }

    public ICommand ExportDirectoryCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching provider clinical registry…");
        try
        {
            PagedResult<DoctorProfileDto>? result = await doctorClient.SearchDoctorsAsync(1, 50, SearchFilter, cancellationToken);
            Doctors.Clear();
            if (result?.Items != null)
            {
                foreach (DoctorProfileDto d in result.Items)
                {
                    Doctors.Add(d);
                }

                if (result.TotalCount > 0)
                {
                    TotalProvidersCount = Math.Max(TotalProvidersCount, result.TotalCount);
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

    private void ExecuteBookAppointment()
    {
        this.navigationService.NavigateTo(WorkspaceId.Appointments);
    }

    private void ExecuteExportDirectory()
    {
        // Provider registry export handler
    }
}
