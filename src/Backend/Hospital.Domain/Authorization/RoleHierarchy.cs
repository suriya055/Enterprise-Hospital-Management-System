namespace Hospital.Domain.Authorization;

/// <summary>
/// Parent-Child inheritance relationship between Roles.
/// </summary>
public sealed class RoleHierarchy
{
    private RoleHierarchy()
    {
    }

    public RoleHierarchy(Guid parentRoleId, Guid childRoleId, DateTimeOffset createdAt)
    {
        if (parentRoleId == childRoleId)
        {
            throw new InvalidOperationException("A role cannot inherit from itself.");
        }

        Id = Guid.NewGuid();
        ParentRoleId = parentRoleId;
        ChildRoleId = childRoleId;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid ParentRoleId { get; private set; }

    public Guid ChildRoleId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public Role? ParentRole { get; private set; }

    public Role? ChildRole { get; private set; }
}
