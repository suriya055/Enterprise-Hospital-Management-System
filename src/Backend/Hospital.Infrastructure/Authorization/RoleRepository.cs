using Hospital.Application.Authorization.Abstractions;
using Hospital.Domain.Authorization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Authorization;

public sealed class RoleRepository(HospitalDbContext dbContext) : IRoleRepository
{
    public Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Roles
            .Include(x => x.RolePermissions)
            .Include(x => x.UserRoles)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Role?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        string normalized = code.Trim().ToUpperInvariant();
        return dbContext.Roles
            .Include(x => x.RolePermissions)
            .Include(x => x.UserRoles)
            .FirstOrDefaultAsync(x => x.Code == normalized, cancellationToken);
    }

    public Task<List<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Roles
            .Include(x => x.RolePermissions)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Role>> GetRolesByUserIdAsync(Guid userAccountId, CancellationToken cancellationToken = default)
    {
        return dbContext.UserRoles
            .Where(ur => ur.UserAccountId == userAccountId)
            .Select(ur => ur.Role!)
            .Where(r => r != null && r.IsActive)
            .ToListAsync(cancellationToken);
    }

    public Task<List<RoleHierarchy>> GetRoleHierarchiesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.RoleHierarchies.ToListAsync(cancellationToken);
    }

    public void Add(Role role) => dbContext.Roles.Add(role);

    public void Update(Role role) => dbContext.Roles.Update(role);

    public void Delete(Role role) => dbContext.Roles.Remove(role);

    public void AddUserRole(UserRole userRole) => dbContext.UserRoles.Add(userRole);

    public void RemoveUserRole(UserRole userRole) => dbContext.UserRoles.Remove(userRole);

    public void AddRolePermission(RolePermission rolePermission) => dbContext.RolePermissions.Add(rolePermission);

    public void RemoveRolePermission(RolePermission rolePermission) => dbContext.RolePermissions.Remove(rolePermission);

    public void AddRoleHierarchy(RoleHierarchy roleHierarchy) => dbContext.RoleHierarchies.Add(roleHierarchy);

    public void RemoveRoleHierarchy(RoleHierarchy roleHierarchy) => dbContext.RoleHierarchies.Remove(roleHierarchy);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => dbContext.SaveChangesAsync(cancellationToken);
}
