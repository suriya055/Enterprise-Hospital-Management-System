using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.EMR.Models;
using Hospital.Application.MasterData.Models;

namespace Hospital.Desktop.Infrastructure.EMR;

public interface IEmrApiClient
{
    Task<PagedResult<ClinicalEncounterDto>?> SearchEncountersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<ClinicalEncounterDto?> StartEncounterAsync(StartEncounterRequest request, CancellationToken cancellationToken = default);

    Task RecordVitalsAsync(Guid encounterId, RecordVitalsRequest request, CancellationToken cancellationToken = default);

    Task UpdateSoapNotesAsync(Guid encounterId, UpdateSoapNotesRequest request, CancellationToken cancellationToken = default);

    Task IssuePrescriptionAsync(Guid encounterId, IssuePrescriptionRequest request, CancellationToken cancellationToken = default);

    Task SignEncounterAsync(Guid encounterId, Guid doctorId, CancellationToken cancellationToken = default);
}

public sealed class EmrApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IEmrApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<ClinicalEncounterDto>?> SearchEncountersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<ClinicalEncounterDto>>($"api/v1/emr/encounters?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<ClinicalEncounterDto?> StartEncounterAsync(StartEncounterRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/emr/encounters", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ClinicalEncounterDto>(cancellationToken: cancellationToken);
    }

    public async Task RecordVitalsAsync(Guid encounterId, RecordVitalsRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/emr/encounters/{encounterId}/vitals", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateSoapNotesAsync(Guid encounterId, UpdateSoapNotesRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/emr/encounters/{encounterId}/soap", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task IssuePrescriptionAsync(Guid encounterId, IssuePrescriptionRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/emr/encounters/{encounterId}/prescriptions", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task SignEncounterAsync(Guid encounterId, Guid doctorId, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/emr/encounters/{encounterId}/sign?doctorId={doctorId}", new { }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
