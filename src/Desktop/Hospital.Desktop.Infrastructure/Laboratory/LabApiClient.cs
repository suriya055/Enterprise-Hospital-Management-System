using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Laboratory.Models;
using Hospital.Application.MasterData.Models;

namespace Hospital.Desktop.Infrastructure.Laboratory;

public interface ILabApiClient
{
    Task<PagedResult<LabOrderDto>?> SearchLabOrdersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<LabOrderDto?> CreateLabOrderAsync(CreateLabOrderRequest request, CancellationToken cancellationToken = default);

    Task CollectSpecimenAsync(Guid labOrderId, CollectSpecimenRequest request, CancellationToken cancellationToken = default);

    Task EnterLabResultsAsync(Guid labOrderId, EnterLabResultsRequest request, CancellationToken cancellationToken = default);

    Task ApproveLabResultAsync(Guid labOrderId, Guid resultId, Guid pathologistId, CancellationToken cancellationToken = default);
}

public sealed class LabApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : ILabApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<LabOrderDto>?> SearchLabOrdersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<LabOrderDto>>($"api/v1/laboratory/orders?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<LabOrderDto?> CreateLabOrderAsync(CreateLabOrderRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/laboratory/orders", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<LabOrderDto>(cancellationToken: cancellationToken);
    }

    public async Task CollectSpecimenAsync(Guid labOrderId, CollectSpecimenRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/laboratory/orders/{labOrderId}/collect-specimen", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task EnterLabResultsAsync(Guid labOrderId, EnterLabResultsRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/laboratory/orders/{labOrderId}/results", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task ApproveLabResultAsync(Guid labOrderId, Guid resultId, Guid pathologistId, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/laboratory/orders/{labOrderId}/results/{resultId}/approve?pathologistId={pathologistId}", new { }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
