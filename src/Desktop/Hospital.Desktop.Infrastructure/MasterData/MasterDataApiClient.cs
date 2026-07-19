using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.MasterData.Models;

namespace Hospital.Desktop.Infrastructure.MasterData;

public interface IMasterDataApiClient
{
    Task<MasterDataDto?> GetHospitalProfileAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<MasterDataDto>?> GetDepartmentsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<PagedResult<MasterDataDto>?> GetRoomsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<PagedResult<MasterDataDto>?> GetBedsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);
}

public sealed class MasterDataApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IMasterDataApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<MasterDataDto?> GetHospitalProfileAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<MasterDataDto>("api/v1/masterdata/hospital-profile", cancellationToken);
    }

    public async Task<PagedResult<MasterDataDto>?> GetDepartmentsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<MasterDataDto>>($"api/v1/masterdata/departments?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<PagedResult<MasterDataDto>?> GetRoomsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<MasterDataDto>>($"api/v1/masterdata/rooms?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<PagedResult<MasterDataDto>?> GetBedsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<MasterDataDto>>($"api/v1/masterdata/beds?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }
}
