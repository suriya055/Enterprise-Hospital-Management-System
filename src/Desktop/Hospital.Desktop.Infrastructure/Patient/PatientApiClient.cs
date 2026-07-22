using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Models;

namespace Hospital.Desktop.Infrastructure.Patient;

public interface IPatientApiClient
{
    Task<PagedResult<PatientDto>?> SearchPatientsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, string? genderFilter = null, string? statusFilter = null, CancellationToken cancellationToken = default);

    Task<PatientDetailDto?> GetPatientByIdAsync(Guid patientId, CancellationToken cancellationToken = default);

    Task<List<DuplicateMatchResult>?> CheckDuplicatesAsync(CheckDuplicateRequest request, CancellationToken cancellationToken = default);

    Task<PatientDto?> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken = default);

    Task UpdatePatientAsync(Guid patientId, UpdatePatientRequest request, CancellationToken cancellationToken = default);

    Task MergePatientsAsync(MergePatientRequest request, CancellationToken cancellationToken = default);

    Task BreakGlassAsync(Guid patientId, string justification, CancellationToken cancellationToken = default);
}

public sealed class PatientApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IPatientApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<PatientDto>?> SearchPatientsAsync(
        int pageNumber = 1,
        int pageSize = 20,
        string? searchTerm = null,
        string? genderFilter = null,
        string? statusFilter = null,
        CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        string url = $"api/v1/patients?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={Uri.EscapeDataString(searchTerm ?? string.Empty)}&genderFilter={Uri.EscapeDataString(genderFilter ?? string.Empty)}&statusFilter={Uri.EscapeDataString(statusFilter ?? string.Empty)}";
        return await httpClient.GetFromJsonAsync<PagedResult<PatientDto>>(url, JsonOptions, cancellationToken);
    }

    public async Task<PatientDetailDto?> GetPatientByIdAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.GetAsync($"api/v1/patients/{patientId}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            string err = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException($"HTTP {(int)response.StatusCode}: {err}");
        }

        return await response.Content.ReadFromJsonAsync<PatientDetailDto>(JsonOptions, cancellationToken);
    }

    public async Task<List<DuplicateMatchResult>?> CheckDuplicatesAsync(CheckDuplicateRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/patients/check-duplicates", request, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<DuplicateMatchResult>>(JsonOptions, cancellationToken);
    }

    public async Task<PatientDto?> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/patients", request, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PatientDto>(JsonOptions, cancellationToken);
    }

    public async Task UpdatePatientAsync(Guid patientId, UpdatePatientRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/patients/{patientId}", request, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task MergePatientsAsync(MergePatientRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/patients/merge", request, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task BreakGlassAsync(Guid patientId, string justification, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/patients/{patientId}/break-glass", justification, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
