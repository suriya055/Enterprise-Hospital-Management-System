using System.Collections.ObjectModel;
using Hospital.Application.Inventory.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Inventory;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Inventory;

public sealed class InventoryWorkspaceViewModel : ViewModelBase
{
    private readonly IInventoryApiClient inventoryClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private InventoryItemDto? selectedItem;

    public InventoryWorkspaceViewModel(IInventoryApiClient inventoryClient, IBusyStateService busyState)
    {
        this.inventoryClient = inventoryClient;
        this.busyState = busyState;

        InventoryItems = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<InventoryItemDto> InventoryItems { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public InventoryItemDto? SelectedItem
    {
        get => selectedItem;
        set => SetProperty(ref selectedItem, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading warehouse stock levels & purchase order console…");
        try
        {
            PagedResult<InventoryItemDto>? result = await inventoryClient.SearchItemsAsync(1, 50, SearchFilter, cancellationToken);
            InventoryItems.Clear();
            if (result?.Items != null)
            {
                foreach (InventoryItemDto item in result.Items)
                {
                    InventoryItems.Add(item);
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
