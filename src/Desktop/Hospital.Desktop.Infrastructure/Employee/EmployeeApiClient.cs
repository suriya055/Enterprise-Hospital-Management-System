using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Employee.Models;
using Hospital.Application.MasterData.Models;

namespace Hospital.Desktop.Infrastructure.Employee;

public interface IEmployeeApiClient
{
    Task<PagedResult<EmployeeDto>?> SearchEmployeesAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<EmployeeDto?> CreateEmployeeAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default);

    Task ProvisionUserAccountAsync(ProvisionUserRequest request, CancellationToken cancellationToken = default);

    Task LockUserAccountAsync(Guid userAccountId, CancellationToken cancellationToken = default);

    Task UnlockUserAccountAsync(Guid userAccountId, CancellationToken cancellationToken = default);
}

public sealed class EmployeeApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IEmployeeApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<EmployeeDto>?> SearchEmployeesAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<EmployeeDto>>($"api/v1/employees?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<EmployeeDto?> CreateEmployeeAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/employees", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EmployeeDto>(cancellationToken: cancellationToken);
    }

    public async Task ProvisionUserAccountAsync(ProvisionUserRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/users/provision", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task LockUserAccountAsync(Guid userAccountId, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/users/{userAccountId}/lock", new { }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task UnlockUserAccountAsync(Guid userAccountId, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/users/{userAccountId}/unlock", new { }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
