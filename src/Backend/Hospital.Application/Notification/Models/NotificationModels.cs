using Hospital.Domain.Notification.Common;

namespace Hospital.Application.Notification.Models;

public sealed record NotificationMessageDto(
    Guid Id,
    string RecipientContact,
    NotificationChannel Channel,
    string TemplateCode,
    string Subject,
    string BodyContent,
    NotificationStatus Status,
    int DeliveryAttemptsCount,
    int MaxRetryAttempts,
    DateTimeOffset? NextRetryAt,
    DateTimeOffset? DeliveredAt);

public sealed record SendNotificationRequest(
    string RecipientContact,
    NotificationChannel Channel,
    string TemplateCode,
    string Subject,
    string BodyContent,
    IDictionary<string, string>? Variables = null);

public sealed record NotificationTemplateDto(
    Guid Id,
    string Code,
    string Name,
    TemplateCategory Category,
    NotificationChannel DefaultChannel,
    string SubjectTemplate,
    string BodyTemplate,
    string Locale);

public sealed record Hl7IntegrationDto(
    Guid Id,
    IntegrationProtocol Protocol,
    string MessageType,
    string MessagePayload,
    bool IsProcessed,
    DateTimeOffset? ProcessedAt);
