using Hospital.Domain.MasterData.Common;
using Hospital.Domain.Notification.Common;

namespace Hospital.Domain.Notification;

public sealed class NotificationMessage : MasterEntity
{
    private readonly List<DeliveryAttempt> attempts = [];
    private readonly List<NotificationTimelineEvent> timelineEvents = [];

    private NotificationMessage()
    {
        RecipientContact = string.Empty;
        TemplateCode = string.Empty;
        Subject = string.Empty;
        BodyContent = string.Empty;
    }

    public NotificationMessage(
        string recipientContact,
        NotificationChannel channel,
        string templateCode,
        string subject,
        string bodyContent,
        int maxRetryAttempts = 3,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), $"NOTIF-{Guid.NewGuid():N}"[..16].ToUpperInvariant(), subject, bodyContent[..Math.Min(100, bodyContent.Length)], 0, tenantId)
    {
        RecipientContact = recipientContact?.Trim() ?? string.Empty;
        Channel = channel;
        TemplateCode = templateCode?.Trim() ?? "DEFAULT";
        Subject = subject?.Trim() ?? string.Empty;
        BodyContent = bodyContent?.Trim() ?? string.Empty;
        MaxRetryAttempts = maxRetryAttempts;
        Status = NotificationStatus.Pending;

        timelineEvents.Add(new NotificationTimelineEvent(Id, "CREATED", $"Notification queued for {recipientContact} via {channel}"));
    }

    public string RecipientContact { get; private set; }

    public NotificationChannel Channel { get; private set; }

    public string TemplateCode { get; private set; }

    public string Subject { get; private set; }

    public string BodyContent { get; private set; }

    public NotificationStatus Status { get; private set; }

    public int DeliveryAttemptsCount { get; private set; }

    public int MaxRetryAttempts { get; private set; }

    public DateTimeOffset? NextRetryAt { get; private set; }

    public DateTimeOffset? DeliveredAt { get; private set; }

    public IReadOnlyCollection<DeliveryAttempt> Attempts => attempts.AsReadOnly();

    public IReadOnlyCollection<NotificationTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void MarkAsProcessing()
    {
        Status = NotificationStatus.Processing;
        timelineEvents.Add(new NotificationTimelineEvent(Id, "PROCESSING", "Notification delivery processing initiated"));
    }

    public void RecordDeliverySuccess(string statusCode, string? responsePayload = null)
    {
        DeliveryAttemptsCount++;
        Status = NotificationStatus.Delivered;
        DeliveredAt = DateTimeOffset.UtcNow;
        NextRetryAt = null;

        attempts.Add(new DeliveryAttempt(Id, DeliveryAttemptsCount, Channel, true, statusCode, responsePayload));
        timelineEvents.Add(new NotificationTimelineEvent(Id, "DELIVERED", $"Successfully delivered on attempt {DeliveryAttemptsCount}"));
    }

    public void RecordDeliveryFailure(string statusCode, string errorMessage, int retryDelaySeconds = 30)
    {
        DeliveryAttemptsCount++;
        attempts.Add(new DeliveryAttempt(Id, DeliveryAttemptsCount, Channel, false, statusCode, null, errorMessage));

        if (DeliveryAttemptsCount >= MaxRetryAttempts)
        {
            Status = NotificationStatus.DeadLettered;
            NextRetryAt = null;
            timelineEvents.Add(new NotificationTimelineEvent(Id, "DEAD_LETTERED", $"Max retry attempts ({MaxRetryAttempts}) exceeded. Moved to DLQ: {errorMessage}"));
        }
        else
        {
            Status = NotificationStatus.Retrying;
            NextRetryAt = DateTimeOffset.UtcNow.AddSeconds(retryDelaySeconds * DeliveryAttemptsCount);
            timelineEvents.Add(new NotificationTimelineEvent(Id, "RETRY_SCHEDULED", $"Attempt {DeliveryAttemptsCount} failed. Next retry scheduled at {NextRetryAt}"));
        }
    }

    public void RetryFromDeadLetter()
    {
        if (Status != NotificationStatus.DeadLettered)
        {
            throw new InvalidOperationException("Only dead-lettered notifications can be retried.");
        }

        Status = NotificationStatus.Pending;
        NextRetryAt = DateTimeOffset.UtcNow;
        timelineEvents.Add(new NotificationTimelineEvent(Id, "DLQ_RETRIED", "Manual DLQ retry requested"));
    }
}

public sealed class NotificationTemplate : MasterEntity
{
    private NotificationTemplate()
    {
        SubjectTemplate = string.Empty;
        BodyTemplate = string.Empty;
        Locale = "en-US";
    }

    public NotificationTemplate(
        string code,
        string name,
        TemplateCategory category,
        NotificationChannel defaultChannel,
        string subjectTemplate,
        string bodyTemplate,
        string locale = "en-US",
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, $"Template for {category}", 0, tenantId)
    {
        Category = category;
        DefaultChannel = defaultChannel;
        SubjectTemplate = subjectTemplate?.Trim() ?? string.Empty;
        BodyTemplate = bodyTemplate?.Trim() ?? string.Empty;
        Locale = locale?.Trim() ?? "en-US";
    }

    public TemplateCategory Category { get; private set; }

    public NotificationChannel DefaultChannel { get; private set; }

    public string SubjectTemplate { get; private set; }

    public string BodyTemplate { get; private set; }

    public string Locale { get; private set; }

    public string RenderBody(IDictionary<string, string> variables)
    {
        ArgumentNullException.ThrowIfNull(variables);
        string rendered = BodyTemplate;
        foreach (KeyValuePair<string, string> kvp in variables)
        {
            rendered = rendered.Replace($"{{{kvp.Key}}}", kvp.Value, StringComparison.OrdinalIgnoreCase);
        }

        return rendered;
    }
}

public sealed class ExternalIntegrationMessage : MasterEntity
{
    private ExternalIntegrationMessage()
    {
        MessageType = string.Empty;
        MessagePayload = string.Empty;
    }

    public ExternalIntegrationMessage(
        IntegrationProtocol protocol,
        string messageType,
        string messagePayload,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), $"INT-{Guid.NewGuid():N}"[..16].ToUpperInvariant(), $"{protocol} {messageType}", "External Integration Message Payload", 0, tenantId)
    {
        Protocol = protocol;
        MessageType = messageType?.Trim() ?? "UNKNOWN";
        MessagePayload = messagePayload;
        IsProcessed = false;
    }

    public IntegrationProtocol Protocol { get; private set; }

    public string MessageType { get; private set; }

    public string MessagePayload { get; private set; }

    public bool IsProcessed { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        IsProcessed = true;
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
