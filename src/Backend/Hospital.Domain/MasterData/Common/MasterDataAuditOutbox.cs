namespace Hospital.Domain.MasterData.Common;

public sealed class AuditMasterDataChange
{
    private AuditMasterDataChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditMasterDataChange(
        string entityType,
        Guid entityId,
        string fieldName,
        string? oldValue,
        string? newValue,
        string changedBy,
        string? reason = null,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType?.Trim() ?? throw new ArgumentNullException(nameof(entityType));
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? throw new ArgumentNullException(nameof(fieldName));
        OldValue = oldValue;
        NewValue = newValue;
        ChangedBy = changedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        TenantId = tenantId;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public string FieldName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; }

    public string? Reason { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}

public sealed class MasterDataOutboxMessage
{
    private MasterDataOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public MasterDataOutboxMessage(
        string eventType,
        string payloadJson,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? throw new ArgumentNullException(nameof(eventType));
        PayloadJson = payloadJson ?? throw new ArgumentNullException(nameof(payloadJson));
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
        ProcessedAt = null;
    }

    public Guid Id { get; private set; }

    public string EventType { get; private set; }

    public string PayloadJson { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
