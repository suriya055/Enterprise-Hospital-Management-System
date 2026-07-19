using System.Collections.ObjectModel;
using Hospital.Application.Billing.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Billing;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Billing;

public sealed class BillingWorkspaceViewModel : ViewModelBase
{
    private readonly IBillingApiClient billingClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private BillingInvoiceDto? selectedInvoice;

    public BillingWorkspaceViewModel(IBillingApiClient billingClient, IBusyStateService busyState)
    {
        this.billingClient = billingClient;
        this.busyState = busyState;

        BillingInvoices = [];
        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
    }

    public ObservableCollection<BillingInvoiceDto> BillingInvoices { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public BillingInvoiceDto? SelectedInvoice
    {
        get => selectedInvoice;
        set => SetProperty(ref selectedInvoice, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading billing invoices & insurance claims console…");
        try
        {
            PagedResult<BillingInvoiceDto>? result = await billingClient.SearchInvoicesAsync(1, 50, SearchFilter, cancellationToken);
            BillingInvoices.Clear();
            if (result?.Items != null)
            {
                foreach (BillingInvoiceDto inv in result.Items)
                {
                    BillingInvoices.Add(inv);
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
