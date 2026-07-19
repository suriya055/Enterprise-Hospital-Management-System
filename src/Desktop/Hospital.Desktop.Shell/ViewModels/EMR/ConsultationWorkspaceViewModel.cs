using System.Collections.ObjectModel;
using Hospital.Application.EMR.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.EMR;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.EMR;

public sealed class ConsultationWorkspaceViewModel : ViewModelBase
{
    private readonly IEmrApiClient emrClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private ClinicalEncounterDto? selectedEncounter;

    public ConsultationWorkspaceViewModel(IEmrApiClient emrClient, IBusyStateService busyState)
    {
        this.emrClient = emrClient;
        this.busyState = busyState;

        Encounters = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<ClinicalEncounterDto> Encounters { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public ClinicalEncounterDto? SelectedEncounter
    {
        get => selectedEncounter;
        set => SetProperty(ref selectedEncounter, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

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
            // Handle error state
        }
#pragma warning restore CA1031
    }
}
