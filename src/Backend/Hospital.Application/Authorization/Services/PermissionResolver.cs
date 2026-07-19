using Hospital.Application.Authorization.Abstractions;
using Hospital.Domain.Authorization;

namespace Hospital.Application.Authorization.Services;

/// <summary>
/// Single source of truth for resolving effective user permissions.
/// Evaluates direct user roles, inherited parent/child roles via DFS, permission lifecycle states,
/// and cycle prevention.
/// </summary>
public sealed class PermissionResolver(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository) : IPermissionResolver
{
    public async Task<IReadOnlySet<string>> ResolveEffectivePermissionsAsync(Guid userAccountId, CancellationToken cancellationToken = default)
    {
        List<Role> directRoles = await roleRepository.GetRolesByUserIdAsync(userAccountId, cancellationToken);
        if (directRoles.Count == 0)
        {
            return new HashSet<string>();
        }

        List<RoleHierarchy> hierarchies = await roleRepository.GetRoleHierarchiesAsync(cancellationToken);

        // Resolve all direct and inherited roles via DFS
        var effectiveRoleIds = new HashSet<Guid>();
        foreach (Role directRole in directRoles.Where(r => r.IsActive))
        {
            TraverseRoleHierarchy(directRole.Id, hierarchies, effectiveRoleIds);
        }

        if (effectiveRoleIds.Count == 0)
        {
            return new HashSet<string>();
        }

        List<Permission> permissions = await permissionRepository.GetPermissionsByRoleIdsAsync(effectiveRoleIds, cancellationToken);

        // Filter out Disabled permissions; include Active and Preview
        var effectiveCodes = permissions
            .Where(p => p.State != PermissionState.Disabled)
            .Select(p => p.Code)
            .ToHashSet();

        return effectiveCodes;
    }

    public async Task<bool> WouldCreateHierarchyCycleAsync(Guid parentRoleId, Guid childRoleId, CancellationToken cancellationToken = default)
    {
        if (parentRoleId == childRoleId)
        {
            return true;
        }

        List<RoleHierarchy> hierarchies = await roleRepository.GetRoleHierarchiesAsync(cancellationToken);

        // If parentRoleId is reachable from childRoleId, adding parent -> child creates a cycle
        var visited = new HashSet<Guid>();
        var queue = new Queue<Guid>();
        queue.Enqueue(childRoleId);

        while (queue.Count > 0)
        {
            Guid current = queue.Dequeue();
            if (current == parentRoleId)
            {
                return true; // Cycle detected
            }

            if (visited.Add(current))
            {
                foreach (RoleHierarchy edge in hierarchies.Where(h => h.ParentRoleId == current))
                {
                    queue.Enqueue(edge.ChildRoleId);
                }
            }
        }

        return false;
    }

    private static void TraverseRoleHierarchy(Guid roleId, List<RoleHierarchy> hierarchies, HashSet<Guid> visited)
    {
        if (!visited.Add(roleId))
        {
            return;
        }

        // Parent roles inherit all permissions of child roles
        foreach (RoleHierarchy edge in hierarchies.Where(h => h.ParentRoleId == roleId))
        {
            TraverseRoleHierarchy(edge.ChildRoleId, hierarchies, visited);
        }
    }
}
