using Hospital.Domain.Authentication;

namespace Hospital.Domain.Authorization;

/// <summary>
/// M2M join entity mapping a UserAccount to a Role with assignment audit metadata.
/// </summary>
public sealed class UserRole
{
    private UserRole()
    {
    }

    public UserRole(Guid userAccountId, Guid roleId, string assignedBy, DateTimeOffset assignedAt)
    {
        Id = Guid.NewGuid();
        UserAccountId = userAccountId;
        RoleId = roleId;
        AssignedBy = assignedBy;
        AssignedAt = assignedAt;
    }

    public Guid Id { get; private set; }

    public Guid UserAccountId { get; private set; }

    public Guid RoleId { get; private set; }

    public string AssignedBy { get; private set; } = string.Empty;

    public DateTimeOffset AssignedAt { get; private set; }

    public UserAccount? UserAccount { get; private set; }

    public Role? Role { get; private set; }
}
