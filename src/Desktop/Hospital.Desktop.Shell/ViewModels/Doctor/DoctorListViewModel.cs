using System.Collections.ObjectModel;
using Hospital.Application.Doctor.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Doctor;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Doctor;

public sealed class DoctorListViewModel : ViewModelBase
{
    private readonly IDoctorApiClient doctorClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private DoctorProfileDto? selectedDoctor;

    public DoctorListViewModel(IDoctorApiClient doctorClient, IBusyStateService busyState)
    {
        this.doctorClient = doctorClient;
        this.busyState = busyState;

        Doctors = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<DoctorProfileDto> Doctors { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public DoctorProfileDto? SelectedDoctor
    {
        get => selectedDoctor;
        set => SetProperty(ref selectedDoctor, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching doctor medical directory…");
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
            }
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state
        }
#pragma warning restore CA1031
    }
}
