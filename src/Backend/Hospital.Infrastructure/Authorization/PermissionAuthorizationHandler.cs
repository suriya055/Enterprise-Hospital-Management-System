using System.Security.Claims;
using Hospital.Application.Authorization.Abstractions;
using Microsoft.AspNetCore.Authorization;

namespace Hospital.Infrastructure.Authorization;

/// <summary>
/// ASP.NET Core AuthorizationHandler evaluating PermissionRequirement using IPermissionResolver.
/// Evaluates PermissionVersion from JWT claims against current system version.
/// </summary>
public sealed class PermissionAuthorizationHandler(
    IPermissionResolver permissionResolver,
    IPermissionCache permissionCache) : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.Identity is null || !context.User.Identity.IsAuthenticated)
        {
            return;
        }

        string? userIdValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out Guid userId))
        {
            return;
        }

        // Validate JWT PermissionVersion claims against active version
        int activeGlobalVersion = await permissionCache.GetGlobalPermissionVersionAsync();
        int activeUserVersion = await permissionCache.GetUserPermissionVersionAsync(userId);

        string? jwtGpvStr = context.User.FindFirstValue("gpv");
        string? jwtUpvStr = context.User.FindFirstValue("upv");

        if (int.TryParse(jwtGpvStr, out int jwtGpv) && int.TryParse(jwtUpvStr, out int jwtUpv))
        {
            if (jwtGpv < activeGlobalVersion || jwtUpv < activeUserVersion)
            {
                // Version mismatch — stale permissions; deny request to force token refresh
                return;
            }
        }

        IReadOnlySet<string> effectivePermissions = await permissionResolver.ResolveEffectivePermissionsAsync(userId);

        if (effectivePermissions.Contains(requirement.PermissionCode, StringComparer.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }
    }
}
