using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Doctor.Models;
using Hospital.Application.MasterData.Models;

namespace Hospital.Desktop.Infrastructure.Doctor;

public interface IDoctorApiClient
{
    Task<PagedResult<DoctorProfileDto>?> SearchDoctorsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<DoctorProfileDto?> CreateDoctorProfileAsync(CreateDoctorProfileRequest request, CancellationToken cancellationToken = default);

    Task GrantDoctorPrivilegeAsync(Guid doctorProfileId, string privilegeCode, string grantedBy, CancellationToken cancellationToken = default);

    Task UpdateDoctorFeesAsync(Guid doctorProfileId, UpdateDoctorFeeRequest request, CancellationToken cancellationToken = default);
}

public sealed class DoctorApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IDoctorApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<DoctorProfileDto>?> SearchDoctorsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<DoctorProfileDto>>($"api/v1/doctors?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<DoctorProfileDto?> CreateDoctorProfileAsync(CreateDoctorProfileRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/doctors", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DoctorProfileDto>(cancellationToken: cancellationToken);
    }

    public async Task GrantDoctorPrivilegeAsync(Guid doctorProfileId, string privilegeCode, string grantedBy, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/doctors/{doctorProfileId}/privileges?privilegeCode={privilegeCode}&grantedBy={grantedBy}", new { }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateDoctorFeesAsync(Guid doctorProfileId, UpdateDoctorFeeRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/doctors/{doctorProfileId}/fees", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
