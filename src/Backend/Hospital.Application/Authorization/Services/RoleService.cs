using Hospital.Application.Authorization.Abstractions;
using Hospital.Application.Authorization.Models;
using Hospital.Application.Authorization.Requests;
using Hospital.Domain.Authorization;
using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Authorization.Services;

public sealed class RoleService(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    IPermissionResolver permissionResolver,
    IPermissionCache permissionCache)
{
    // Segregation of Duties (SoD) forbidden pairs
    private static readonly (string Role1, string Role2)[] ForbiddenRolePairs =
    [
        ("CASHIER", "ACCOUNTANT"),
        ("PHARMACIST", "BILLING_APPROVE"),
        ("DOCTOR", "READ_ONLY_AUDITOR"),
    ];

    public async Task<Result<RoleDto>> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default)
    {
        Role? existing = await roleRepository.GetByCodeAsync(request.Code, cancellationToken);
        if (existing is not null)
        {
            return Result<RoleDto>.Failure(Error.Conflict("Role.AlreadyExists", $"Role code '{request.Code}' already exists."));
        }

        var role = new Role(request.Code, request.Name, request.Description, request.IsSystemRole);
        roleRepository.Add(role);
        await roleRepository.SaveChangesAsync(cancellationToken);
        await permissionCache.InvalidateGlobalAsync(cancellationToken);

        return Result<RoleDto>.Success(MapToDto(role, []));
    }

    public async Task<Result<List<RoleDto>>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        List<Role> roles = await roleRepository.GetAllAsync(cancellationToken);
        List<RoleDto> dtos = [];

        foreach (Role role in roles)
        {
            List<Permission> perms = await permissionRepository.GetPermissionsByRoleIdsAsync([role.Id], cancellationToken);
            dtos.Add(MapToDto(role, perms.Select(p => p.Code).ToList()));
        }

        return Result<List<RoleDto>>.Success(dtos);
    }

    public async Task<Result> AssignRolePermissionsAsync(AssignRolePermissionsRequest request, string currentUserId, CancellationToken cancellationToken = default)
    {
        Role? role = await roleRepository.GetByIdAsync(request.RoleId, cancellationToken);
        if (role is null)
        {
            return Result.Failure(Error.NotFound("Role.NotFound", $"Role with ID '{request.RoleId}' was not found."));
        }

        List<Permission> existingPerms = await permissionRepository.GetPermissionsByRoleIdsAsync([role.Id], cancellationToken);

        foreach (Permission perm in existingPerms)
        {
            var rp = role.RolePermissions.FirstOrDefault(x => x.PermissionId == perm.Id);
            if (rp is not null)
            {
                roleRepository.RemoveRolePermission(rp);
            }
        }

        foreach (string code in request.PermissionCodes.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            Permission? perm = await permissionRepository.GetByCodeAsync(code, cancellationToken);
            if (perm is not null)
            {
                roleRepository.AddRolePermission(new RolePermission(role.Id, perm.Id, currentUserId, DateTimeOffset.UtcNow));
                permissionRepository.AddAuditChange(new AuditPermissionChange(
                    "Role",
                    role.Id,
                    perm.Code,
                    "Granted",
                    currentUserId,
                    "Role permissions updated",
                    DateTimeOffset.UtcNow));
            }
        }

        await roleRepository.SaveChangesAsync(cancellationToken);
        await permissionCache.InvalidateGlobalAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> AssignUserRolesAsync(AssignUserRolesRequest request, string currentUserId, CancellationToken cancellationToken = default)
    {
        // Check Segregation of Duties (SoD)
        foreach (var (role1, role2) in ForbiddenRolePairs)
        {
            if (request.RoleCodes.Contains(role1, StringComparer.OrdinalIgnoreCase) &&
                request.RoleCodes.Contains(role2, StringComparer.OrdinalIgnoreCase))
            {
                return Result.Failure(Error.Validation("SoD.Violation", $"Segregation of Duties Violation: Cannot assign both '{role1}' and '{role2}' to the same user."));
            }
        }

        List<Role> currentRoles = await roleRepository.GetRolesByUserIdAsync(request.UserAccountId, cancellationToken);

        foreach (Role role in currentRoles)
        {
            var ur = role.UserRoles.FirstOrDefault(x => x.UserAccountId == request.UserAccountId);
            if (ur is not null)
            {
                roleRepository.RemoveUserRole(ur);
            }
        }

        foreach (string code in request.RoleCodes.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            Role? role = await roleRepository.GetByCodeAsync(code, cancellationToken);
            if (role is not null && role.IsActive)
            {
                roleRepository.AddUserRole(new UserRole(request.UserAccountId, role.Id, currentUserId, DateTimeOffset.UtcNow));
                permissionRepository.AddAuditChange(new AuditPermissionChange(
                    "User",
                    request.UserAccountId,
                    role.Code,
                    "RoleAssigned",
                    currentUserId,
                    "User roles updated",
                    DateTimeOffset.UtcNow));
            }
        }

        await roleRepository.SaveChangesAsync(cancellationToken);
        await permissionCache.InvalidateUserAsync(request.UserAccountId, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> AddRoleHierarchyAsync(RoleHierarchyRequest request, CancellationToken cancellationToken = default)
    {
        bool wouldCycle = await permissionResolver.WouldCreateHierarchyCycleAsync(request.ParentRoleId, request.ChildRoleId, cancellationToken);
        if (wouldCycle)
        {
            return Result.Failure(Error.Conflict("Hierarchy.CycleDetected", "Adding this parent-child role relationship would create a circular dependency loop."));
        }

        roleRepository.AddRoleHierarchy(new RoleHierarchy(request.ParentRoleId, request.ChildRoleId, DateTimeOffset.UtcNow));
        await roleRepository.SaveChangesAsync(cancellationToken);
        await permissionCache.InvalidateGlobalAsync(cancellationToken);

        return Result.Success();
    }

    private static RoleDto MapToDto(Role role, List<string> assignedPermissions) =>
        new(
            role.Id,
            role.Code,
            role.Name,
            role.Description,
            role.IsSystemRole,
            role.IsActive,
            role.CreatedAt,
            assignedPermissions);
}
