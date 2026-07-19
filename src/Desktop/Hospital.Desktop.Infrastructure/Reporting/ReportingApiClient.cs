using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Reporting.Models;
using Hospital.Domain.Reporting.Common;

namespace Hospital.Desktop.Infrastructure.Reporting;

public interface IReportingApiClient
{
    Task<ExecutiveDashboardDto?> GetExecutiveDashboardAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);

    Task<ClinicalKpiDto?> GetClinicalKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);

    Task<OperationalKpiDto?> GetOperationalKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);

    Task<FinancialKpiDto?> GetFinancialKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);

    Task<SupplyChainKpiDto?> GetSupplyChainKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);
}

public sealed class ReportingApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IReportingApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<ExecutiveDashboardDto?> GetExecutiveDashboardAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<ExecutiveDashboardDto>($"api/v1/reporting/dashboard/executive?period={(int)period}", cancellationToken);
    }

    public async Task<ClinicalKpiDto?> GetClinicalKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<ClinicalKpiDto>($"api/v1/reporting/kpis/clinical?period={(int)period}", cancellationToken);
    }

    public async Task<OperationalKpiDto?> GetOperationalKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<OperationalKpiDto>($"api/v1/reporting/kpis/operational?period={(int)period}", cancellationToken);
    }

    public async Task<FinancialKpiDto?> GetFinancialKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<FinancialKpiDto>($"api/v1/reporting/kpis/financial?period={(int)period}", cancellationToken);
    }

    public async Task<SupplyChainKpiDto?> GetSupplyChainKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<SupplyChainKpiDto>($"api/v1/reporting/kpis/supply-chain?period={(int)period}", cancellationToken);
    }
}
