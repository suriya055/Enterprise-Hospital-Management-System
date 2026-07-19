using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Hospital.Application.Authorization.Abstractions;
using Hospital.Domain.Authentication;
using Hospital.Domain.Authorization;

namespace Hospital.Application.Authorization.Services;

public sealed class ClaimsBuilder(
    IRoleRepository roleRepository,
    IPermissionResolver permissionResolver,
    IPermissionCache permissionCache) : IClaimsBuilder
{
    public async Task<List<Claim>> BuildAuthorizationClaimsAsync(UserAccount userAccount, CancellationToken cancellationToken = default)
    {
        List<Role> roles = await roleRepository.GetRolesByUserIdAsync(userAccount.Id, cancellationToken);
        IReadOnlySet<string> effectivePermissions = await permissionResolver.ResolveEffectivePermissionsAsync(userAccount.Id, cancellationToken);

        int gpv = await permissionCache.GetGlobalPermissionVersionAsync(cancellationToken);
        int upv = await permissionCache.GetUserPermissionVersionAsync(userAccount.Id, cancellationToken);
        int psv = await permissionCache.GetPermissionSchemaVersionAsync(cancellationToken);

        string permsHash = ComputePermissionsHash(effectivePermissions);

        var claims = new List<Claim>
        {
            new("gpv", gpv.ToString()),
            new("upv", upv.ToString()),
            new("psv", psv.ToString()),
            new("perms_hash", permsHash),
        };

        foreach (Role role in roles.Where(r => r.IsActive))
        {
            claims.Add(new Claim("roles", role.Code));
        }

        return claims;
    }

    private static string ComputePermissionsHash(IReadOnlySet<string> permissions)
    {
        string joined = string.Join(",", permissions.OrderBy(p => p, StringComparer.Ordinal));
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(joined));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
