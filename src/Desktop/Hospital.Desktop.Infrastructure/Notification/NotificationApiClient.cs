using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Notification.Models;
using Hospital.Domain.Notification.Common;

namespace Hospital.Desktop.Infrastructure.Notification;

public interface INotificationApiClient
{
    Task<IReadOnlyList<NotificationMessageDto>?> GetNotificationsAsync(NotificationStatus? status = null, CancellationToken cancellationToken = default);

    Task<NotificationMessageDto?> SendNotificationAsync(SendNotificationRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationTemplateDto>?> GetTemplatesAsync(CancellationToken cancellationToken = default);

    Task<NotificationMessageDto?> RetryDeadLetteredAsync(Guid notificationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Hl7IntegrationDto>?> GetHl7IntegrationMessagesAsync(CancellationToken cancellationToken = default);
}

public sealed class NotificationApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : INotificationApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<IReadOnlyList<NotificationMessageDto>?> GetNotificationsAsync(NotificationStatus? status = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        string query = status.HasValue ? $"?status={(int)status.Value}" : string.Empty;
        return await httpClient.GetFromJsonAsync<IReadOnlyList<NotificationMessageDto>>($"api/v1/notification/messages{query}", cancellationToken);
    }

    public async Task<NotificationMessageDto?> SendNotificationAsync(SendNotificationRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/notification/send", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<NotificationMessageDto>(cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationTemplateDto>?> GetTemplatesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<IReadOnlyList<NotificationTemplateDto>>("api/v1/notification/templates", cancellationToken);
    }

    public async Task<NotificationMessageDto?> RetryDeadLetteredAsync(Guid notificationId, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/notification/dlq/retry", notificationId, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<NotificationMessageDto>(cancellationToken);
    }

    public async Task<IReadOnlyList<Hl7IntegrationDto>?> GetHl7IntegrationMessagesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<IReadOnlyList<Hl7IntegrationDto>>("api/v1/notification/integrations/hl7", cancellationToken);
    }
}
