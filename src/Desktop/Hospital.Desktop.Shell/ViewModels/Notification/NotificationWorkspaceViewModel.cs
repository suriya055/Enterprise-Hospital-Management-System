using System.Collections.ObjectModel;
using Hospital.Application.Notification.Models;
using Hospital.Desktop.Infrastructure.Notification;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Notification;

public sealed class NotificationWorkspaceViewModel : ViewModelBase
{
    private readonly INotificationApiClient notificationClient;
    private readonly IBusyStateService busyState;

    private NotificationMessageDto? selectedNotification;

    public NotificationWorkspaceViewModel(INotificationApiClient notificationClient, IBusyStateService busyState)
    {
        this.notificationClient = notificationClient;
        this.busyState = busyState;

        Notifications = [];
        Templates = [];
        Hl7Messages = [];

        RefreshCommand = new AsyncRelayCommand(ExecuteRefreshAsync);
        RetryDlqCommand = new AsyncRelayCommand(ExecuteRetryDlqAsync, () => SelectedNotification is not null);
    }

    public ObservableCollection<NotificationMessageDto> Notifications { get; }

    public ObservableCollection<NotificationTemplateDto> Templates { get; }

    public ObservableCollection<Hl7IntegrationDto> Hl7Messages { get; }

    public NotificationMessageDto? SelectedNotification
    {
        get => selectedNotification;
        set
        {
            if (SetProperty(ref selectedNotification, value))
            {
                RetryDlqCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public AsyncRelayCommand RefreshCommand { get; }

    public AsyncRelayCommand RetryDlqCommand { get; }

    private async Task ExecuteRefreshAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Refreshing notifications & integration hub logs…");
        try
        {
            Notifications.Clear();
            IReadOnlyList<NotificationMessageDto>? list = await notificationClient.GetNotificationsAsync(null, cancellationToken);
            if (list is not null)
            {
                foreach (NotificationMessageDto item in list)
                {
                    Notifications.Add(item);
                }
            }

            Templates.Clear();
            IReadOnlyList<NotificationTemplateDto>? templateList = await notificationClient.GetTemplatesAsync(cancellationToken);
            if (templateList is not null)
            {
                foreach (NotificationTemplateDto t in templateList)
                {
                    Templates.Add(t);
                }
            }

            Hl7Messages.Clear();
            IReadOnlyList<Hl7IntegrationDto>? hl7List = await notificationClient.GetHl7IntegrationMessagesAsync(cancellationToken);
            if (hl7List is not null)
            {
                foreach (Hl7IntegrationDto h in hl7List)
                {
                    Hl7Messages.Add(h);
                }
            }
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state
        }
#pragma warning restore CA1031
    }

    private async Task ExecuteRetryDlqAsync(CancellationToken cancellationToken)
    {
        if (SelectedNotification is null)
        {
            return;
        }

        using IDisposable busyHandle = busyState.Begin($"Retrying dead-lettered notification {SelectedNotification.Id}…");
        try
        {
            await notificationClient.RetryDeadLetteredAsync(SelectedNotification.Id, cancellationToken);
            await ExecuteRefreshAsync(cancellationToken);
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state
        }
#pragma warning restore CA1031
    }
}
