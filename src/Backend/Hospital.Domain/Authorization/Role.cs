namespace Hospital.Domain.Authorization;

/// <summary>
/// Aggregate root representing a Role in the system.
/// Separates System (Platform) Roles from Business (Hospital) Roles.
/// </summary>
public sealed class Role
{
    private readonly List<RolePermission> rolePermissions = [];
    private readonly List<UserRole> userRoles = [];
    private readonly List<RoleHierarchy> parentHierarchies = [];
    private readonly List<RoleHierarchy> childHierarchies = [];

    private Role()
    {
    }

    public Role(
        string code,
        string name,
        string description,
        bool isSystemRole = false,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Description = description.Trim();
        IsSystemRole = isSystemRole;
        IsActive = true;
        TenantId = tenantId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public bool IsSystemRole { get; private set; }

    public bool IsActive { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public IReadOnlyCollection<RolePermission> RolePermissions => rolePermissions.AsReadOnly();

    public IReadOnlyCollection<UserRole> UserRoles => userRoles.AsReadOnly();

    public IReadOnlyCollection<RoleHierarchy> ParentHierarchies => parentHierarchies.AsReadOnly();

    public IReadOnlyCollection<RoleHierarchy> ChildHierarchies => childHierarchies.AsReadOnly();

    public void UpdateDetails(string name, string description, DateTimeOffset updatedAt)
    {
        Name = name.Trim();
        Description = description.Trim();
        UpdatedAt = updatedAt;
    }

    public void Activate(DateTimeOffset updatedAt)
    {
        IsActive = true;
        UpdatedAt = updatedAt;
    }

    public void Deactivate(DateTimeOffset updatedAt)
    {
        if (IsSystemRole)
        {
            throw new InvalidOperationException("System roles cannot be deactivated.");
        }

        IsActive = false;
        UpdatedAt = updatedAt;
    }
}
