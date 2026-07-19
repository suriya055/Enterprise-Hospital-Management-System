namespace Hospital.Domain.Notification.ValueObjects;

public sealed record NotificationRecipient(
    string ContactAddress,
    string RecipientName,
    string RecipientRole);

public sealed record TemplateVariable(
    string VariableName,
    string DefaultValue,
    string Description);

public sealed record DeliveryStatusDetail(
    string Channel,
    int AttemptNumber,
    string StatusCode,
    string? ErrorMessage,
    DateTimeOffset AttemptedAt);
