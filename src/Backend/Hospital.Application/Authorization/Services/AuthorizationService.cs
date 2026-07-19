using Hospital.Application.Authorization.Abstractions;
using Hospital.Application.Authorization.Models;
using Hospital.Domain.Authorization;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Authorization.Services;

public sealed class AuthorizationService(
    IPermissionResolver permissionResolver,
    IPermissionCache permissionCache,
    IRoleRepository roleRepository)
{
    public async Task<Result<UserPermissionSetDto>> GetUserPermissionSetAsync(Guid userAccountId, CancellationToken cancellationToken = default)
    {
        IReadOnlySet<string>? cached = await permissionCache.GetUserPermissionsAsync(userAccountId, cancellationToken);
        if (cached is null)
        {
            cached = await permissionResolver.ResolveEffectivePermissionsAsync(userAccountId, cancellationToken);
            await permissionCache.SetUserPermissionsAsync(userAccountId, cached, cancellationToken);
        }

        List<Role> roles = await roleRepository.GetRolesByUserIdAsync(userAccountId, cancellationToken);

        int gpv = await permissionCache.GetGlobalPermissionVersionAsync(cancellationToken);
        int upv = await permissionCache.GetUserPermissionVersionAsync(userAccountId, cancellationToken);
        int psv = await permissionCache.GetPermissionSchemaVersionAsync(cancellationToken);

        var dto = new UserPermissionSetDto(
            userAccountId,
            gpv,
            upv,
            psv,
            cached.ToList(),
            roles.Where(r => r.IsActive).Select(r => r.Code).ToList());

        return Result<UserPermissionSetDto>.Success(dto);
    }

    public async Task<bool> HasPermissionAsync(Guid userAccountId, string permissionCode, CancellationToken cancellationToken = default)
    {
        Result<UserPermissionSetDto> result = await GetUserPermissionSetAsync(userAccountId, cancellationToken);
        if (result.IsFailure)
        {
            return false;
        }

        return result.Value.EffectivePermissions.Contains(permissionCode, StringComparer.OrdinalIgnoreCase);
    }
}
