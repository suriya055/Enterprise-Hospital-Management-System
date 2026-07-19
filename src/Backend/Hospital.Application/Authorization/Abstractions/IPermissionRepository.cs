using Hospital.Domain.Authorization;

namespace Hospital.Application.Authorization.Abstractions;

/// <summary>
/// Data access contract for Permission queries and catalogue queries.
/// </summary>
public interface IPermissionRepository
{
    Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Permission?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<List<Permission>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<List<PermissionCategory>> GetCategoriesWithGroupsAsync(CancellationToken cancellationToken = default);

    Task<List<Permission>> GetPermissionsByRoleIdsAsync(IEnumerable<Guid> roleIds, CancellationToken cancellationToken = default);

    void AddPermission(Permission permission);

    void AddCategory(PermissionCategory category);

    void AddGroup(PermissionGroup group);

    void AddAuditChange(AuditPermissionChange audit);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
