namespace Hospital.Domain.Notification.Common;

public enum NotificationChannel
{
    Email = 0,
    Sms = 1,
    WhatsApp = 2,
    Push = 3,
    Webhook = 4,
}

public enum NotificationStatus
{
    Draft = 0,
    Pending = 1,
    Processing = 2,
    Delivered = 3,
    Failed = 4,
    Retrying = 5,
    DeadLettered = 6,
}

public enum TemplateCategory
{
    Appointment = 0,
    ClinicalEMR = 1,
    Laboratory = 2,
    Pharmacy = 3,
    Billing = 4,
    Inventory = 5,
    SystemAlert = 6,
}

public enum IntegrationProtocol
{
    HL7v2 = 0,
    FHIR_R4 = 1,
    RestWebhook = 2,
    PaymentGateway = 3,
}
