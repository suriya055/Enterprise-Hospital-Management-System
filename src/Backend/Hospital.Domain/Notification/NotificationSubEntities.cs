using Hospital.Domain.Notification.Common;

namespace Hospital.Domain.Notification;

public sealed class DeliveryAttempt
{
    private DeliveryAttempt()
    {
        StatusCode = string.Empty;
    }

    public DeliveryAttempt(
        Guid notificationMessageId,
        int attemptNumber,
        NotificationChannel channel,
        bool isSuccess,
        string statusCode,
        string? responsePayload = null,
        string? errorMessage = null)
    {
        Id = Guid.NewGuid();
        NotificationMessageId = notificationMessageId;
        AttemptNumber = attemptNumber;
        Channel = channel;
        IsSuccess = isSuccess;
        StatusCode = statusCode?.Trim() ?? "UNKNOWN";
        ResponsePayload = responsePayload;
        ErrorMessage = errorMessage;
        AttemptedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid NotificationMessageId { get; private set; }

    public int AttemptNumber { get; private set; }

    public NotificationChannel Channel { get; private set; }

    public bool IsSuccess { get; private set; }

    public string StatusCode { get; private set; }

    public string? ResponsePayload { get; private set; }

    public string? ErrorMessage { get; private set; }

    public DateTimeOffset AttemptedAt { get; private set; }
}

public sealed class NotificationTimelineEvent
{
    private NotificationTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public NotificationTimelineEvent(Guid aggregateId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        AggregateId = aggregateId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid AggregateId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditNotificationChange
{
    private AuditNotificationChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditNotificationChange(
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
        EntityType = entityType?.Trim() ?? "NotificationEntity";
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? string.Empty;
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

public sealed class NotificationOutboxMessage
{
    private NotificationOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public NotificationOutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "NOTIFICATION_EVENT";
        PayloadJson = payloadJson;
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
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
