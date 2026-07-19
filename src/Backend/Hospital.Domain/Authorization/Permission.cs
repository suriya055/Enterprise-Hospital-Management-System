namespace Hospital.Domain.Authorization;

/// <summary>
/// Fine-grained permission entity representing a single action capability.
/// </summary>
public sealed class Permission
{
    private Permission()
    {
    }

    public Permission(
        PermissionCode code,
        string name,
        string description,
        Guid categoryId,
        Guid groupId,
        string action,
        PermissionState state = PermissionState.Active,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        Code = code.Value;
        Name = name.Trim();
        Description = description.Trim();
        CategoryId = categoryId;
        GroupId = groupId;
        Action = action.Trim().ToUpperInvariant();
        State = state;
        TenantId = tenantId;
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public Guid CategoryId { get; private set; }

    public Guid GroupId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public PermissionState State { get; private set; }

    public Guid? TenantId { get; private set; }

    public PermissionCategory? Category { get; private set; }

    public PermissionGroup? Group { get; private set; }

    public void UpdateState(PermissionState newState)
    {
        State = newState;
    }

    public void UpdateMetadata(string name, string description)
    {
        Name = name.Trim();
        Description = description.Trim();
    }
}
