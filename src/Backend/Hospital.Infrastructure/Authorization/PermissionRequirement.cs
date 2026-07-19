using Microsoft.AspNetCore.Authorization;

namespace Hospital.Infrastructure.Authorization;

/// <summary>
/// Custom authorization requirement matching a specific permission code.
/// </summary>
public sealed class PermissionRequirement(string permissionCode) : IAuthorizationRequirement
{
    public string PermissionCode { get; } = permissionCode;
}
