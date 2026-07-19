using Hospital.Domain.Notification;
using Hospital.Domain.Notification.Common;
using Xunit;

namespace Hospital.UnitTests.Notification;

public class NotificationEngineTests
{
    [Fact]
    public void NotificationMessage_InitializesInPendingStatus()
    {
        // Arrange & Act
        var notification = new NotificationMessage(
            "patient@example.com",
            NotificationChannel.Email,
            "APPOINTMENT_CONFIRMATION",
            "Appointment Confirmation",
            "Dear John Doe, your appointment is confirmed.",
            maxRetryAttempts: 3);

        // Assert
        Assert.Equal(NotificationStatus.Pending, notification.Status);
        Assert.Equal("patient@example.com", notification.RecipientContact);
        Assert.Equal(0, notification.DeliveryAttemptsCount);
        Assert.Equal(3, notification.MaxRetryAttempts);
    }

    [Fact]
    public void RecordDeliverySuccess_TransitionsToDelivered()
    {
        // Arrange
        var notification = new NotificationMessage(
            "+15550199",
            NotificationChannel.Sms,
            "CRITICAL_LAB_ALERT",
            "Critical Lab Alert",
            "Urgent: Critical result recorded.");

        notification.MarkAsProcessing();

        // Act
        notification.RecordDeliverySuccess("200_OK", "{\"sms_id\":\"MSG123\"}");

        // Assert
        Assert.Equal(NotificationStatus.Delivered, notification.Status);
        Assert.NotNull(notification.DeliveredAt);
        Assert.Equal(1, notification.DeliveryAttemptsCount);
        Assert.Single(notification.Attempts);
    }

    [Fact]
    public void RecordDeliveryFailure_RetriesUntilMaxAttemptsExceeded_ThenDeadLetters()
    {
        // Arrange
        var notification = new NotificationMessage(
            "user@domain.com",
            NotificationChannel.Email,
            "INVOICE_GENERATED",
            "Invoice",
            "Invoice generated.",
            maxRetryAttempts: 2);

        // Act 1: First Failure -> Scheduled for retry
        notification.RecordDeliveryFailure("500_SERVER_ERROR", "SMTP Server Unavailable", retryDelaySeconds: 10);
        Assert.Equal(NotificationStatus.Retrying, notification.Status);
        Assert.NotNull(notification.NextRetryAt);
        Assert.Equal(1, notification.DeliveryAttemptsCount);

        // Act 2: Second Failure -> Max attempts reached (2), moved to DLQ
        notification.RecordDeliveryFailure("503_SERVICE_UNAVAILABLE", "Connection Timed Out", retryDelaySeconds: 10);
        Assert.Equal(NotificationStatus.DeadLettered, notification.Status);
        Assert.Null(notification.NextRetryAt);
        Assert.Equal(2, notification.DeliveryAttemptsCount);
    }

    [Fact]
    public void RetryFromDeadLetter_ResetsStatusToPending()
    {
        // Arrange
        var notification = new NotificationMessage(
            "user@domain.com",
            NotificationChannel.Email,
            "INVOICE_GENERATED",
            "Invoice",
            "Invoice generated.",
            maxRetryAttempts: 1);

        notification.RecordDeliveryFailure("500_ERROR", "Failure", retryDelaySeconds: 5);
        Assert.Equal(NotificationStatus.DeadLettered, notification.Status);

        // Act
        notification.RetryFromDeadLetter();

        // Assert
        Assert.Equal(NotificationStatus.Pending, notification.Status);
        Assert.NotNull(notification.NextRetryAt);
    }

    [Fact]
    public void NotificationTemplate_RendersPlaceholdersCorrectly()
    {
        // Arrange
        var template = new NotificationTemplate(
            "TEST_TEMPLATE",
            "Test Template",
            TemplateCategory.Appointment,
            NotificationChannel.Email,
            "Subject for {PatientName}",
            "Hello {PatientName}, your appointment is on {AppointmentDate} with Dr. {DoctorName}.");

        var variables = new Dictionary<string, string>
        {
            { "PatientName", "Alice Smith" },
            { "AppointmentDate", "2026-08-01" },
            { "DoctorName", "Bob Jones" },
        };

        // Act
        string rendered = template.RenderBody(variables);

        // Assert
        Assert.Equal("Hello Alice Smith, your appointment is on 2026-08-01 with Dr. Bob Jones.", rendered);
    }
}
