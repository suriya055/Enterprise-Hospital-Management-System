using Hospital.Application.Authorization.Abstractions;
using Hospital.Domain.Authorization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Authorization;

public sealed class PermissionRepository(HospitalDbContext dbContext) : IPermissionRepository
{
    public Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Permissions
            .Include(x => x.Category)
            .Include(x => x.Group)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Permission?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        string normalized = code.Trim().ToUpperInvariant();
        return dbContext.Permissions
            .Include(x => x.Category)
            .Include(x => x.Group)
            .FirstOrDefaultAsync(x => x.Code == normalized, cancellationToken);
    }

    public Task<List<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Permissions
            .Include(x => x.Category)
            .Include(x => x.Group)
            .OrderBy(x => x.Code)
            .ToListAsync(cancellationToken);
    }

    public Task<List<PermissionCategory>> GetCategoriesWithGroupsAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.PermissionCategories
            .Include(x => x.Groups)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Permission>> GetPermissionsByRoleIdsAsync(IEnumerable<Guid> roleIds, CancellationToken cancellationToken = default)
    {
        List<Guid> ids = roleIds.ToList();
        return dbContext.RolePermissions
            .Where(rp => ids.Contains(rp.RoleId))
            .Select(rp => rp.Permission!)
            .Where(p => p != null)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public void AddPermission(Permission permission) => dbContext.Permissions.Add(permission);

    public void AddCategory(PermissionCategory category) => dbContext.PermissionCategories.Add(category);

    public void AddGroup(PermissionGroup group) => dbContext.PermissionGroups.Add(group);

    public void AddAuditChange(AuditPermissionChange audit) => dbContext.AuditPermissionChanges.Add(audit);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => dbContext.SaveChangesAsync(cancellationToken);
}
