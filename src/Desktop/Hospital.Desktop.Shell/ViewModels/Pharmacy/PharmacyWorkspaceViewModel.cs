using System.Collections.ObjectModel;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Pharmacy.Models;
using Hospital.Desktop.Infrastructure.Pharmacy;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Pharmacy;

public sealed class PharmacyWorkspaceViewModel : ViewModelBase
{
    private readonly IPharmacyApiClient pharmacyClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private PharmacyOrderDto? selectedPharmacyOrder;

    public PharmacyWorkspaceViewModel(IPharmacyApiClient pharmacyClient, IBusyStateService busyState)
    {
        this.pharmacyClient = pharmacyClient;
        this.busyState = busyState;

        PharmacyOrders = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<PharmacyOrderDto> PharmacyOrders { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public PharmacyOrderDto? SelectedPharmacyOrder
    {
        get => selectedPharmacyOrder;
        set => SetProperty(ref selectedPharmacyOrder, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading pharmacy prescription intake & dispensing worklist…");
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
            // Handle error state
        }
#pragma warning restore CA1031
    }
}
