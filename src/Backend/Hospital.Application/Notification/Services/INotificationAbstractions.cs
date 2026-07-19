using Hospital.Application.Notification.Models;
using Hospital.Domain.Notification.Common;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Notification.Services;

public interface INotificationDispatcher
{
    Task<Result<NotificationMessageDto>> DispatchNotificationAsync(SendNotificationRequest request, CancellationToken cancellationToken = default);
}

public interface IIntegrationAdapterEngine
{
    Task<Result<Hl7IntegrationDto>> TransformToHl7v2Async(string eventType, string payloadJson, CancellationToken cancellationToken = default);
}

public interface INotificationService
{
    Task<Result<NotificationMessageDto>> QueueNotificationAsync(SendNotificationRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<NotificationMessageDto>>> GetNotificationsAsync(NotificationStatus? status = null, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<NotificationTemplateDto>>> GetTemplatesAsync(CancellationToken cancellationToken = default);

    Task<Result<NotificationMessageDto>> RetryDeadLetteredAsync(Guid notificationId, CancellationToken cancellationToken = default);
}
