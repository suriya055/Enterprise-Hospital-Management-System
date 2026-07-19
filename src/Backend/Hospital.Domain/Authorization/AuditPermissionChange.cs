namespace Hospital.Domain.Authorization;

/// <summary>
/// Immutable audit entity recording any role or permission modification event.
/// </summary>
public sealed class AuditPermissionChange
{
    private AuditPermissionChange()
    {
    }

    public AuditPermissionChange(
        string entityType,
        Guid entityId,
        string permissionCode,
        string action,
        string changedBy,
        string reason,
        DateTimeOffset changedAt)
    {
        Id = Guid.NewGuid();
        EntityType = entityType.Trim();
        EntityId = entityId;
        PermissionCode = permissionCode.Trim();
        Action = action.Trim();
        ChangedBy = changedBy.Trim();
        Reason = reason.Trim();
        ChangedAt = changedAt;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; } = string.Empty;

    public Guid EntityId { get; private set; }

    public string PermissionCode { get; private set; } = string.Empty;

    public string Action { get; private set; } = string.Empty;

    public string ChangedBy { get; private set; } = string.Empty;

    public string Reason { get; private set; } = string.Empty;

    public DateTimeOffset ChangedAt { get; private set; }
}
