using System.Collections.ObjectModel;
using Hospital.Application.Laboratory.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Laboratory;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Laboratory;

public sealed class LabWorkspaceViewModel : ViewModelBase
{
    private readonly ILabApiClient labClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private LabOrderDto? selectedLabOrder;

    public LabWorkspaceViewModel(ILabApiClient labClient, IBusyStateService busyState)
    {
        this.labClient = labClient;
        this.busyState = busyState;

        LabOrders = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<LabOrderDto> LabOrders { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public LabOrderDto? SelectedLabOrder
    {
        get => selectedLabOrder;
        set => SetProperty(ref selectedLabOrder, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading laboratory accession worklist & verified reports…");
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
            // Handle error state
        }
#pragma warning restore CA1031
    }
}
