using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Billing.Models;
using Hospital.Application.MasterData.Models;

namespace Hospital.Desktop.Infrastructure.Billing;

public interface IBillingApiClient
{
    Task<PagedResult<BillingInvoiceDto>?> SearchInvoicesAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<BillingInvoiceDto?> CreateInvoiceAsync(CreateInvoiceRequest request, CancellationToken cancellationToken = default);

    Task<InsuranceClaimDto?> SubmitInsuranceClaimAsync(Guid invoiceId, SubmitClaimRequest request, CancellationToken cancellationToken = default);

    Task<PaymentReceiptDto?> RecordPaymentAsync(Guid invoiceId, RecordPaymentRequest request, CancellationToken cancellationToken = default);
}

public sealed class BillingApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IBillingApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<BillingInvoiceDto>?> SearchInvoicesAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<BillingInvoiceDto>>($"api/v1/billing/invoices?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<BillingInvoiceDto?> CreateInvoiceAsync(CreateInvoiceRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/billing/invoices", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BillingInvoiceDto>(cancellationToken: cancellationToken);
    }

    public async Task<InsuranceClaimDto?> SubmitInsuranceClaimAsync(Guid invoiceId, SubmitClaimRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/billing/invoices/{invoiceId}/claims", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InsuranceClaimDto>(cancellationToken: cancellationToken);
    }

    public async Task<PaymentReceiptDto?> RecordPaymentAsync(Guid invoiceId, RecordPaymentRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/billing/invoices/{invoiceId}/payments", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PaymentReceiptDto>(cancellationToken: cancellationToken);
    }
}
