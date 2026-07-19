using Hospital.Application.Reporting.Models;
using Hospital.Domain.Reporting.Common;
using Hospital.Desktop.Infrastructure.Reporting;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Reporting;

public sealed class ReportingWorkspaceViewModel : ViewModelBase
{
    private readonly IReportingApiClient reportingClient;
    private readonly IBusyStateService busyState;

    private ExecutiveDashboardDto? executiveDashboard;
    private ClinicalKpiDto? clinicalKpis;
    private FinancialKpiDto? financialKpis;
    private OperationalKpiDto? operationalKpis;
    private SupplyChainKpiDto? supplyChainKpis;

    public ReportingWorkspaceViewModel(IReportingApiClient reportingClient, IBusyStateService busyState)
    {
        this.reportingClient = reportingClient;
        this.busyState = busyState;

        RefreshCommand = new AsyncRelayCommand(ExecuteRefreshAsync);
    }

    public ExecutiveDashboardDto? ExecutiveDashboard
    {
        get => executiveDashboard;
        set => SetProperty(ref executiveDashboard, value);
    }

    public ClinicalKpiDto? ClinicalKpis
    {
        get => clinicalKpis;
        set => SetProperty(ref clinicalKpis, value);
    }

    public FinancialKpiDto? FinancialKpis
    {
        get => financialKpis;
        set => SetProperty(ref financialKpis, value);
    }

    public OperationalKpiDto? OperationalKpis
    {
        get => operationalKpis;
        set => SetProperty(ref operationalKpis, value);
    }

    public SupplyChainKpiDto? SupplyChainKpis
    {
        get => supplyChainKpis;
        set => SetProperty(ref supplyChainKpis, value);
    }

    public AsyncRelayCommand RefreshCommand { get; }

    private async Task ExecuteRefreshAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Refreshing executive analytics & KPI dashboards…");
        try
        {
            ExecutiveDashboard = await reportingClient.GetExecutiveDashboardAsync(TimePeriod.Monthly, cancellationToken);
            ClinicalKpis = await reportingClient.GetClinicalKpisAsync(TimePeriod.Monthly, cancellationToken);
            FinancialKpis = await reportingClient.GetFinancialKpisAsync(TimePeriod.Monthly, cancellationToken);
            OperationalKpis = await reportingClient.GetOperationalKpisAsync(TimePeriod.Monthly, cancellationToken);
            SupplyChainKpis = await reportingClient.GetSupplyChainKpisAsync(TimePeriod.Monthly, cancellationToken);
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state
        }
#pragma warning restore CA1031
    }
}
