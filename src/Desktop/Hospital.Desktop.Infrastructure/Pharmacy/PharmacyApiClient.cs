using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Pharmacy.Models;

namespace Hospital.Desktop.Infrastructure.Pharmacy;

public interface IPharmacyApiClient
{
    Task<PagedResult<PharmacyOrderDto>?> SearchPharmacyOrdersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<PharmacyOrderDto?> CreatePharmacyOrderAsync(CreatePharmacyOrderRequest request, CancellationToken cancellationToken = default);

    Task VerifyPrescriptionAsync(Guid pharmacyOrderId, VerifyPrescriptionRequest request, CancellationToken cancellationToken = default);

    Task DispenseMedicationAsync(Guid pharmacyOrderId, DispenseMedicationRequest request, CancellationToken cancellationToken = default);

    Task RecordHandoverAsync(Guid pharmacyOrderId, RecordHandoverRequest request, CancellationToken cancellationToken = default);
}

public sealed class PharmacyApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IPharmacyApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<PharmacyOrderDto>?> SearchPharmacyOrdersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<PharmacyOrderDto>>($"api/v1/pharmacy/orders?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<PharmacyOrderDto?> CreatePharmacyOrderAsync(CreatePharmacyOrderRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/pharmacy/orders", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PharmacyOrderDto>(cancellationToken: cancellationToken);
    }

    public async Task VerifyPrescriptionAsync(Guid pharmacyOrderId, VerifyPrescriptionRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/pharmacy/orders/{pharmacyOrderId}/verify", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task DispenseMedicationAsync(Guid pharmacyOrderId, DispenseMedicationRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/pharmacy/orders/{pharmacyOrderId}/dispense", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task RecordHandoverAsync(Guid pharmacyOrderId, RecordHandoverRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/pharmacy/orders/{pharmacyOrderId}/handover", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
