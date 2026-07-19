using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Models;

namespace Hospital.Desktop.Infrastructure.Patient;

public interface IPatientApiClient
{
    Task<PagedResult<PatientDto>?> SearchPatientsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<PatientDto?> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken = default);

    Task MergePatientsAsync(MergePatientRequest request, CancellationToken cancellationToken = default);

    Task BreakGlassAsync(Guid patientId, string justification, CancellationToken cancellationToken = default);
}

public sealed class PatientApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IPatientApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<PatientDto>?> SearchPatientsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<PatientDto>>($"api/v1/patients?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<PatientDto?> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/patients", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PatientDto>(cancellationToken: cancellationToken);
    }

    public async Task MergePatientsAsync(MergePatientRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/patients/merge", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task BreakGlassAsync(Guid patientId, string justification, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/patients/{patientId}/break-glass", justification, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
