using System.Collections.ObjectModel;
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
    private PatientDto? selectedPatient;

    public PatientListViewModel(IPatientApiClient patientClient, IBusyStateService busyState)
    {
        this.patientClient = patientClient;
        this.busyState = busyState;

        Patients = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<PatientDto> Patients { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public PatientDto? SelectedPatient
    {
        get => selectedPatient;
        set => SetProperty(ref selectedPatient, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching patient records by MRN/Name…");
        try
        {
            PagedResult<PatientDto>? result = await patientClient.SearchPatientsAsync(1, 50, SearchFilter, cancellationToken);
            Patients.Clear();
            if (result?.Items != null)
            {
                foreach (PatientDto p in result.Items)
                {
                    Patients.Add(p);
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
