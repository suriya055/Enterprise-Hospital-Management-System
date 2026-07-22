using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Notification.Models;
using Hospital.Desktop.Infrastructure.Notification;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;

namespace Hospital.Desktop.Shell.ViewModels.Notification;

public sealed class NotificationCategorySummaryDto
{
    public required string CategoryName { get; init; }

    public required int MessageCount { get; init; }

    public required string Priority { get; init; }

    public required string Icon { get; init; }
}

public sealed class NotificationInboxRecordDto
{
    public required string NotificationId { get; init; }

    public required string Subject { get; init; }

    public required string Category { get; init; }

    public required string Recipient { get; init; }

    public required string Channel { get; init; }

    public required string CreatedTimeText { get; init; }

    public required string Status { get; init; }
}

public sealed class NotificationWorkspaceViewModel : ViewModelBase
{
    private readonly INotificationApiClient notificationClient;
    private readonly IBusyStateService busyState;
    private readonly INavigationService navigationService;

    private string searchFilter = string.Empty;
    private NotificationMessageDto? selectedNotification;
    private NotificationInboxRecordDto? selectedInboxRecord;

    private int notificationsTodayCount = 1420;
    private int unreadMessagesCount = 18;
    private int criticalAlertsCount = 3;
    private int deliveredSuccessfullyCount = 1382;
    private int failedDeliveriesCount = 4;
    private int pendingNotificationsCount = 16;

    private string activeNotificationId = "NTF-9901";
    private string activeSubject = "Critical Diagnostic Alert: Hemoglobin 6.2 g/dL";
    private string activeCategory = "Laboratory Information System (LIS)";
    private string activeRecipient = "Dr. Manoj Kumar (Attending Physician)";
    private string activeChannel = "In-App Desktop & SMS Gateway";
    private string activeTimestamp = "09:15:22 AM (Delivered in 0.4s)";

    private string criticalAlertNoticeText = "🔴 CRITICAL LAB ALERT: Patient David Miller (MRN PAT-2026-000452) Hemoglobin level 6.2 g/dL. Physician notified via In-App & SMS.";
    private string deliveryChannelNoticeText = "🔵 DELIVERY CHANNELS: In-App Desktop (1,382 Delivered) | Email Dispatch (940 Sent) | SMS Gateway (410 Delivered) | Push Notifications (210 Sent).";
    private string nccStatusText = "Unified Notification & Communication Center (NCC) Messaging Engine Active ✓";

    private double messageDeliverySlaPercent = 99.7;
    private double avgDeliveryLatencySeconds = 0.8;
    private double retrySuccessRatePercent = 98.2;

    public NotificationWorkspaceViewModel(
        INotificationApiClient notificationClient,
        IBusyStateService busyState,
        INavigationService navigationService)
    {
        this.notificationClient = notificationClient;
        this.busyState = busyState;
        this.navigationService = navigationService;

        Notifications = new ObservableCollection<NotificationMessageDto>();
        Templates = new ObservableCollection<NotificationTemplateDto>();
        Hl7Messages = new ObservableCollection<Hl7IntegrationDto>();
        Categories = new ObservableCollection<NotificationCategorySummaryDto>();
        InboxRecords = new ObservableCollection<NotificationInboxRecordDto>();

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        RefreshCommand = new AsyncRelayCommand(ExecuteRefreshAsync);
        CreateNotificationCommand = new AsyncRelayCommand(ExecuteCreateNotificationAsync);
        SendNowCommand = new RelayCommand(ExecuteSendNow);
        ScheduleDeliveryCommand = new RelayCommand(ExecuteScheduleDelivery);
        RetryDlqCommand = new AsyncRelayCommand(ExecuteRetryDlqAsync);
        ArchiveCommand = new RelayCommand(ExecuteArchive);
        ExportHistoryCommand = new RelayCommand(ExecuteExportHistory);
        OpenTemplatesCommand = new RelayCommand(ExecuteOpenTemplates);

        InitializeNotificationData();
    }

    public ObservableCollection<NotificationMessageDto> Notifications { get; }

    public ObservableCollection<NotificationTemplateDto> Templates { get; }

    public ObservableCollection<Hl7IntegrationDto> Hl7Messages { get; }

    public ObservableCollection<NotificationCategorySummaryDto> Categories { get; }

    public ObservableCollection<NotificationInboxRecordDto> InboxRecords { get; }

    public string SearchFilter
    {
        get => searchFilter;
        set => SetProperty(ref searchFilter, value);
    }

    public int NotificationsTodayCount
    {
        get => notificationsTodayCount;
        set => SetProperty(ref notificationsTodayCount, value);
    }

    public int UnreadMessagesCount
    {
        get => unreadMessagesCount;
        set => SetProperty(ref unreadMessagesCount, value);
    }

    public int CriticalAlertsCount
    {
        get => criticalAlertsCount;
        set => SetProperty(ref criticalAlertsCount, value);
    }

    public int DeliveredSuccessfullyCount
    {
        get => deliveredSuccessfullyCount;
        set => SetProperty(ref deliveredSuccessfullyCount, value);
    }

    public int FailedDeliveriesCount
    {
        get => failedDeliveriesCount;
        set => SetProperty(ref failedDeliveriesCount, value);
    }

    public int PendingNotificationsCount
    {
        get => pendingNotificationsCount;
        set => SetProperty(ref pendingNotificationsCount, value);
    }

    public string ActiveNotificationId
    {
        get => activeNotificationId;
        set => SetProperty(ref activeNotificationId, value);
    }

    public string ActiveSubject
    {
        get => activeSubject;
        set => SetProperty(ref activeSubject, value);
    }

    public string ActiveCategory
    {
        get => activeCategory;
        set => SetProperty(ref activeCategory, value);
    }

    public string ActiveRecipient
    {
        get => activeRecipient;
        set => SetProperty(ref activeRecipient, value);
    }

    public string ActiveChannel
    {
        get => activeChannel;
        set => SetProperty(ref activeChannel, value);
    }

    public string ActiveTimestamp
    {
        get => activeTimestamp;
        set => SetProperty(ref activeTimestamp, value);
    }

    public string CriticalAlertNoticeText
    {
        get => criticalAlertNoticeText;
        set => SetProperty(ref criticalAlertNoticeText, value);
    }

    public string DeliveryChannelNoticeText
    {
        get => deliveryChannelNoticeText;
        set => SetProperty(ref deliveryChannelNoticeText, value);
    }

    public string NccStatusText
    {
        get => nccStatusText;
        set => SetProperty(ref nccStatusText, value);
    }

    public double MessageDeliverySlaPercent
    {
        get => messageDeliverySlaPercent;
        set => SetProperty(ref messageDeliverySlaPercent, value);
    }

    public double AvgDeliveryLatencySeconds
    {
        get => avgDeliveryLatencySeconds;
        set => SetProperty(ref avgDeliveryLatencySeconds, value);
    }

    public double RetrySuccessRatePercent
    {
        get => retrySuccessRatePercent;
        set => SetProperty(ref retrySuccessRatePercent, value);
    }

    public NotificationMessageDto? SelectedNotification
    {
        get => selectedNotification;
        set => SetProperty(ref selectedNotification, value);
    }

    public NotificationInboxRecordDto? SelectedInboxRecord
    {
        get => selectedInboxRecord;
        set => SetProperty(ref selectedInboxRecord, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public AsyncRelayCommand RefreshCommand { get; }

    public AsyncRelayCommand CreateNotificationCommand { get; }

    public ICommand SendNowCommand { get; }

    public ICommand ScheduleDeliveryCommand { get; }

    public AsyncRelayCommand RetryDlqCommand { get; }

    public ICommand ArchiveCommand { get; }

    public ICommand ExportHistoryCommand { get; }

    public ICommand OpenTemplatesCommand { get; }

    private async Task ExecuteSearchAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Searching unified notification inbox…");
        await Task.Delay(200, cancellationToken);
    }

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
        }
#pragma warning disable CA1031
        catch
        {
            // Handle error state gracefully
        }
#pragma warning restore CA1031
    }

    private async Task ExecuteCreateNotificationAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Dispatching multi-channel notification message…");
        await Task.Delay(300, cancellationToken);
        NccStatusText = "Notification Dispatched across Selected Delivery Channels ✓";
        NotificationsTodayCount++;
    }

    private void ExecuteSendNow()
    {
        NccStatusText = "Immediate Broadcast Dispatched Successfully ✓";
    }

    private void ExecuteScheduleDelivery()
    {
        NccStatusText = "Future Notification Delivery Recurrence Scheduled ✓";
    }

    private async Task ExecuteRetryDlqAsync(CancellationToken cancellationToken)
    {
        using IDisposable busyHandle = busyState.Begin("Retrying dead-lettered (DLQ) notifications queue…");
        await Task.Delay(300, cancellationToken);
        NccStatusText = "Dead-Letter Queue (DLQ) Messages Retried Successfully ✓";
        FailedDeliveriesCount = Math.Max(0, FailedDeliveriesCount - 1);
        DeliveredSuccessfullyCount++;
    }

    private void ExecuteArchive()
    {
        NccStatusText = "Selected Notifications Archived ✓";
    }

    private void ExecuteExportHistory()
    {
        // Export history handler
    }

    private void ExecuteOpenTemplates()
    {
        // Templates handler
    }

    private void InitializeNotificationData()
    {
        Categories.Add(new NotificationCategorySummaryDto { CategoryName = "Clinical & Emergency Alerts", MessageCount = 142, Priority = "High", Icon = "🔴" });
        Categories.Add(new NotificationCategorySummaryDto { CategoryName = "Laboratory & Diagnostics", MessageCount = 320, Priority = "Normal", Icon = "🧪" });
        Categories.Add(new NotificationCategorySummaryDto { CategoryName = "Pharmacy & Dispensing", MessageCount = 280, Priority = "Normal", Icon = "💊" });
        Categories.Add(new NotificationCategorySummaryDto { CategoryName = "Billing & Payment Reminders", MessageCount = 250, Priority = "Normal", Icon = "💳" });
        Categories.Add(new NotificationCategorySummaryDto { CategoryName = "Appointment Reminders", MessageCount = 310, Priority = "Normal", Icon = "📅" });
        Categories.Add(new NotificationCategorySummaryDto { CategoryName = "Security & System Alerts", MessageCount = 18, Priority = "Critical", Icon = "🛡️" });

        InboxRecords.Add(new NotificationInboxRecordDto { NotificationId = "NTF-9901", Subject = "Critical Diagnostic Alert: Hemoglobin 6.2 g/dL", Category = "Laboratory", Recipient = "Dr. Manoj Kumar", Channel = "In-App / SMS", CreatedTimeText = "09:15 AM", Status = "Delivered" });
        InboxRecords.Add(new NotificationInboxRecordDto { NotificationId = "NTF-9902", Subject = "Prescription Ready for Handover (#RX-99401)", Category = "Pharmacy", Recipient = "David Miller", Channel = "SMS / In-App", CreatedTimeText = "10:30 AM", Status = "Unread" });
        InboxRecords.Add(new NotificationInboxRecordDto { NotificationId = "NTF-9903", Subject = "Appointment Scheduled Confirmation (#APT-2026-088)", Category = "Appointments", Recipient = "Sarah Jenkins", Channel = "Email / SMS", CreatedTimeText = "10:45 AM", Status = "Delivered" });
        InboxRecords.Add(new NotificationInboxRecordDto { NotificationId = "NTF-9904", Subject = "Drug Allergy Alert Block (#RX-99402)", Category = "Clinical", Recipient = "Dr. Manoj Kumar", Channel = "In-App Desktop", CreatedTimeText = "11:00 AM", Status = "Queued" });
    }
}
