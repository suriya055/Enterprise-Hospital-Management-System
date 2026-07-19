using Hospital.Domain.Authorization;

namespace Hospital.Application.Authorization.Abstractions;

/// <summary>
/// Data access contract for Role aggregate operations.
/// </summary>
public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Role?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<List<Role>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<List<Role>> GetRolesByUserIdAsync(Guid userAccountId, CancellationToken cancellationToken = default);

    Task<List<RoleHierarchy>> GetRoleHierarchiesAsync(CancellationToken cancellationToken = default);

    void Add(Role role);

    void Update(Role role);

    void Delete(Role role);

    void AddUserRole(UserRole userRole);

    void RemoveUserRole(UserRole userRole);

    void AddRolePermission(RolePermission rolePermission);

    void RemoveRolePermission(RolePermission rolePermission);

    void AddRoleHierarchy(RoleHierarchy roleHierarchy);

    void RemoveRoleHierarchy(RoleHierarchy roleHierarchy);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
