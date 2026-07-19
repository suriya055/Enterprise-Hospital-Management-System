using Hospital.Domain.Notification;
using Hospital.Domain.Notification.Common;

namespace Hospital.Infrastructure.Notification.Seed;

public static class SeedNotificationProvider
{
    public static List<NotificationTemplate> GetSeedNotificationTemplates()
    {
        return [
            new NotificationTemplate(
                "APPOINTMENT_CONFIRMATION",
                "Appointment Confirmation",
                TemplateCategory.Appointment,
                NotificationChannel.Email,
                "Appointment Confirmation for {PatientName}",
                "Dear {PatientName}, your appointment with Dr. {DoctorName} is confirmed for {AppointmentTime}."),

            new NotificationTemplate(
                "CRITICAL_LAB_ALERT",
                "Critical Laboratory Result Alert",
                TemplateCategory.Laboratory,
                NotificationChannel.Sms,
                "URGENT: Critical Lab Alert for Patient {PatientName}",
                "CRITICAL ALERT: Patient {PatientName} has a critical lab result for parameter {ParameterName}. Value: {Value}."),

            new NotificationTemplate(
                "PRESCRIPTION_READY",
                "Prescription Ready for Pickup",
                TemplateCategory.Pharmacy,
                NotificationChannel.Sms,
                "Your Prescription is Ready",
                "Hello {PatientName}, your prescription {MedicationName} is verified and ready for pickup at the Pharmacy."),

            new NotificationTemplate(
                "INVOICE_GENERATED",
                "Invoice & Receipt Notification",
                TemplateCategory.Billing,
                NotificationChannel.Email,
                "Invoice #{InvoiceNumber} Generated",
                "Dear {PatientName}, invoice #{InvoiceNumber} for amount ${TotalAmount} has been generated.")
        ];
    }
}
