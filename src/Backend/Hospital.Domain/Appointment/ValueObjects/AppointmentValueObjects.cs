namespace Hospital.Domain.Appointment.ValueObjects;

public sealed record QueueMetadata(
    int QueueNumber,
    int QueuePosition,
    int EstimatedWaitTimeMinutes);

public sealed record SlotLockInfo(
    DateTimeOffset HoldExpiresAt,
    string ReservedBySessionId);

public sealed record VisitReadinessInfo(
    bool IsInsuranceVerified = true,
    bool IsConsentCompleted = true,
    bool IsFastingConfirmed = false,
    bool IsPreLabUploaded = false);
