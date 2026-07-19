namespace Hospital.Domain.Authorization;

/// <summary>
/// M2M join entity mapping a Role to a Permission with grant audit metadata.
/// </summary>
public sealed class RolePermission
{
    private RolePermission()
    {
    }

    public RolePermission(Guid roleId, Guid permissionId, string grantedBy, DateTimeOffset grantedAt)
    {
        Id = Guid.NewGuid();
        RoleId = roleId;
        PermissionId = permissionId;
        GrantedBy = grantedBy;
        GrantedAt = grantedAt;
    }

    public Guid Id { get; private set; }

    public Guid RoleId { get; private set; }

    public Guid PermissionId { get; private set; }

    public string GrantedBy { get; private set; } = string.Empty;

    public DateTimeOffset GrantedAt { get; private set; }

    public Role? Role { get; private set; }

    public Permission? Permission { get; private set; }
}
