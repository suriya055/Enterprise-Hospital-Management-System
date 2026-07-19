using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Authorization.Models;

namespace Hospital.Desktop.Infrastructure.Authorization;

public interface IRbacApiClient
{
    Task<List<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);

    Task<RoleDto> CreateRoleAsync(string code, string name, string description, bool isSystemRole = false, CancellationToken cancellationToken = default);

    Task AssignRolePermissionsAsync(Guid roleId, List<string> permissionCodes, CancellationToken cancellationToken = default);

    Task AssignUserRolesAsync(Guid userAccountId, List<string> roleCodes, CancellationToken cancellationToken = default);

    Task<UserPermissionSetDto> GetCurrentUserPermissionsAsync(CancellationToken cancellationToken = default);

    Task<List<PermissionCategoryDto>> GetPermissionCatalogTreeAsync(CancellationToken cancellationToken = default);

    Task<PermissionMatrixDto> GetPermissionMatrixAsync(CancellationToken cancellationToken = default);
}

public sealed class RbacApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IRbacApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<List<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        List<RoleDto>? result = await httpClient.GetFromJsonAsync<List<RoleDto>>("api/v1/rbac/roles", cancellationToken);
        return result ?? [];
    }

    public async Task<RoleDto> CreateRoleAsync(string code, string name, string description, bool isSystemRole = false, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        var request = new { Code = code, Name = name, Description = description, IsSystemRole = isSystemRole };
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/rbac/roles", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        RoleDto? dto = await response.Content.ReadFromJsonAsync<RoleDto>(cancellationToken: cancellationToken);
        return dto ?? throw new InvalidOperationException("Empty response received from role creation.");
    }

    public async Task AssignRolePermissionsAsync(Guid roleId, List<string> permissionCodes, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/rbac/roles/{roleId}/permissions", permissionCodes, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task AssignUserRolesAsync(Guid userAccountId, List<string> roleCodes, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v1/rbac/users/{userAccountId}/roles", roleCodes, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<UserPermissionSetDto> GetCurrentUserPermissionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        UserPermissionSetDto? result = await httpClient.GetFromJsonAsync<UserPermissionSetDto>("api/v1/rbac/users/me/permissions", cancellationToken);
        return result ?? throw new InvalidOperationException("User permission set not returned.");
    }

    public async Task<List<PermissionCategoryDto>> GetPermissionCatalogTreeAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        List<PermissionCategoryDto>? result = await httpClient.GetFromJsonAsync<List<PermissionCategoryDto>>("api/v1/rbac/permissions/categories", cancellationToken);
        return result ?? [];
    }

    public async Task<PermissionMatrixDto> GetPermissionMatrixAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        PermissionMatrixDto? result = await httpClient.GetFromJsonAsync<PermissionMatrixDto>("api/v1/rbac/permissions/matrix", cancellationToken);
        return result ?? throw new InvalidOperationException("Permission matrix not returned.");
    }
}
