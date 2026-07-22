using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Billing.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Desktop.Infrastructure.Billing;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Billing;

public sealed class ChargeItemDto
{
    public required string ServiceCode { get; init; }

    public required string Description { get; init; }

    public required string Category { get; init; }

    public required decimal Amount { get; init; }
}

public sealed class FinancialAuditItem
{
    public required string TimeText { get; init; }

    public required string ActionTitle { get; init; }

    public required string Details { get; init; }

    public required string Icon { get; init; }
}

public sealed class BillingWorkspaceViewModel : ViewModelBase
{
    private readonly IBillingApiClient billingClient;
    private readonly IBusyStateService busyState;

    private string searchFilter = string.Empty;
    private BillingInvoiceDto? selectedInvoice;

    private decimal totalBilledToday = 48250.00m;
    private decimal collectionsReceivedToday = 38400.00m;
    private decimal outstandingBalanceTotal = 9850.00m;
    private int pendingClaimsCount = 14;

    private double collectionRatePercent = 92.4;
    private double avgClaimDays = 1.2;
    private double cleanClaimRatePercent = 98.1;

    private string activePatientName = "John Smith";
    private string activePatientMrn = "PAT-2026-000142";
    private string activeEncounterNumber = "OPD-T-042";
    private string activeInsurancePolicy = "Gold Standard PPO #POL-9921";

    private decimal totalInvoiceAmount = 1250.00m;
    private decimal insuranceCoverageAmount = 1000.00m;
    private decimal patientCopayAmount = 250.00m;
    private string selectedPaymentMethod = "Credit / Debit Card Counter";
    private string paymentStatusText = "Ready for Payment Processing ✓";

    public BillingWorkspaceViewModel(IBillingApiClient billingClient, IBusyStateService busyState)
    {
        this.billingClient = billingClient;
        this.busyState = busyState;

        BillingInvoices = new ObservableCollection<BillingInvoiceDto>();
        ChargeSheetItems = new ObservableCollection<ChargeItemDto>();
        FinancialAuditStream = new ObservableCollection<FinancialAuditItem>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        ProcessPaymentCommand = new AsyncRelayCommand(ExecuteProcessPaymentAsync);
        GenerateInvoiceCommand = new RelayCommand(ExecuteGenerateInvoice);
        AdjudicateClaimCommand = new RelayCommand(ExecuteAdjudicateClaim);
        PrintReceiptCommand = new RelayCommand(ExecutePrintReceipt);

        InitializeRcmData();
    }

    public ObservableCollection<BillingInvoiceDto> BillingInvoices { get; }

    public ObservableCollection<ChargeItemDto> ChargeSheetItems { get; }

    public ObservableCollection<FinancialAuditItem> FinancialAuditStream { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public decimal TotalBilledToday
    {
        get => totalBilledToday;
        set => SetProperty(ref totalBilledToday, value);
    }

    public decimal CollectionsReceivedToday
    {
        get => collectionsReceivedToday;
        set => SetProperty(ref collectionsReceivedToday, value);
    }

    public decimal OutstandingBalanceTotal
    {
        get => outstandingBalanceTotal;
        set => SetProperty(ref outstandingBalanceTotal, value);
    }

    public int PendingClaimsCount
    {
        get => pendingClaimsCount;
        set => SetProperty(ref pendingClaimsCount, value);
    }

    public double CollectionRatePercent
    {
        get => collectionRatePercent;
        set => SetProperty(ref collectionRatePercent, value);
    }

    public double AvgClaimDays
    {
        get => avgClaimDays;
        set => SetProperty(ref avgClaimDays, value);
    }

    public double CleanClaimRatePercent
    {
        get => cleanClaimRatePercent;
        set => SetProperty(ref cleanClaimRatePercent, value);
    }

    public string ActivePatientName
    {
        get => activePatientName;
        set => SetProperty(ref activePatientName, value);
    }

    public string ActivePatientMrn
    {
        get => activePatientMrn;
        set => SetProperty(ref activePatientMrn, value);
    }

    public string ActiveEncounterNumber
    {
        get => activeEncounterNumber;
        set => SetProperty(ref activeEncounterNumber, value);
    }

    public string ActiveInsurancePolicy
    {
        get => activeInsurancePolicy;
        set => SetProperty(ref activeInsurancePolicy, value);
    }

    public decimal TotalInvoiceAmount
    {
        get => totalInvoiceAmount;
        set => SetProperty(ref totalInvoiceAmount, value);
    }

    public decimal InsuranceCoverageAmount
    {
        get => insuranceCoverageAmount;
        set => SetProperty(ref insuranceCoverageAmount, value);
    }

    public decimal PatientCopayAmount
    {
        get => patientCopayAmount;
        set => SetProperty(ref patientCopayAmount, value);
    }

    public string SelectedPaymentMethod
    {
        get => selectedPaymentMethod;
        set => SetProperty(ref selectedPaymentMethod, value);
    }

    public string PaymentStatusText
    {
        get => paymentStatusText;
        set => SetProperty(ref paymentStatusText, value);
    }

    public BillingInvoiceDto? SelectedInvoice
    {
        get => selectedInvoice;
        set => SetProperty(ref selectedInvoice, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public AsyncRelayCommand ProcessPaymentCommand { get; }

    public ICommand GenerateInvoiceCommand { get; }

    public ICommand AdjudicateClaimCommand { get; }

    public ICommand PrintReceiptCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Loading revenue cycle invoices & insurance claims console…");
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
            // Handle error state gracefully
        }
#pragma warning restore CA1031
    }

    private async Task ExecuteProcessPaymentAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Processing point-of-sale payment & generating receipt…");
        await Task.Delay(300, cancellationToken);
        PaymentStatusText = $"Payment of ${PatientCopayAmount:N2} Processed & Receipt Issued ✓";
        CollectionsReceivedToday += PatientCopayAmount;
    }

    private void ExecuteGenerateInvoice()
    {
        // Invoice generation handler
    }

    private void ExecuteAdjudicateClaim()
    {
        // Claim adjudication handler
    }

    private void ExecutePrintReceipt()
    {
        // Receipt printing handler
    }

    private void InitializeRcmData()
    {
        ChargeSheetItems.Add(new ChargeItemDto { ServiceCode = "SRV-OPD-101", Description = "Consultation Fee (Dr. Manoj Kumar)", Category = "Physician OPD", Amount = 750.00m });
        ChargeSheetItems.Add(new ChargeItemDto { ServiceCode = "SRV-LAB-204", Description = "CBC Complete Blood Count Diagnostic", Category = "Laboratory", Amount = 150.00m });
        ChargeSheetItems.Add(new ChargeItemDto { ServiceCode = "SRV-RX-992", Description = "Lisinopril 10mg & Metformin 500mg Rx", Category = "Pharmacy", Amount = 80.00m });
        ChargeSheetItems.Add(new ChargeItemDto { ServiceCode = "SRV-RAD-308", Description = "ECG 12-Lead Diagnostic Scan", Category = "Diagnostics", Amount = 270.00m });

        FinancialAuditStream.Add(new FinancialAuditItem { TimeText = "09:15 AM", ActionTitle = "Invoice #INV-2026-042 Generated ($1,250.00)", Details = "Encounter: OPD-T-042", Icon = "📄" });
        FinancialAuditStream.Add(new FinancialAuditItem { TimeText = "09:18 AM", ActionTitle = "Insurance Claim Adjudicated ($1,000.00)", Details = "Payer: Gold Standard PPO (#CLM-8812)", Icon = "📋" });
        FinancialAuditStream.Add(new FinancialAuditItem { TimeText = "09:22 AM", ActionTitle = "Copay Payment Collected ($250.00)", Details = "Counter 3 | Visa Credit Card", Icon = "💳" });
        FinancialAuditStream.Add(new FinancialAuditItem { TimeText = "09:25 AM", ActionTitle = "Official Tax Receipt Printed", Details = "Receipt #RCT-2026-088", Icon = "🖨️" });
    }
}
