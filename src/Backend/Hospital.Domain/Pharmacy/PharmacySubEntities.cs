using Hospital.Domain.Pharmacy.Common;

namespace Hospital.Domain.Pharmacy;

public sealed class PharmacistVerification
{
    private PharmacistVerification()
    {
        Notes = string.Empty;
        Status = VerificationStatus.PendingReview;
    }

    public PharmacistVerification(Guid pharmacyOrderId, Guid pharmacistId, string? notes = null)
    {
        Id = Guid.NewGuid();
        PharmacyOrderId = pharmacyOrderId;
        PharmacistId = pharmacistId;
        Notes = notes?.Trim() ?? "Pharmacist clinical check complete. Safe to dispense.";
        Status = VerificationStatus.Verified;
        VerifiedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PharmacyOrderId { get; private set; }

    public Guid PharmacistId { get; private set; }

    public string Notes { get; private set; }

    public VerificationStatus Status { get; private set; }

    public DateTimeOffset VerifiedAt { get; private set; }
}

public sealed class DispensingRecord
{
    private DispensingRecord()
    {
        OriginalMedicationName = string.Empty;
        DispensedMedicationName = string.Empty;
        BatchNumber = string.Empty;
        LotNumber = string.Empty;
    }

    public DispensingRecord(
        Guid pharmacyOrderId,
        string originalMedicationName,
        string? substitutedDrugName,
        string batchNumber,
        string lotNumber,
        DateTimeOffset expiryDate,
        int quantityDispensed,
        Guid pharmacistId)
    {
        Id = Guid.NewGuid();
        PharmacyOrderId = pharmacyOrderId;
        OriginalMedicationName = originalMedicationName?.Trim() ?? string.Empty;
        SubstitutedDrugName = substitutedDrugName?.Trim();
        DispensedMedicationName = !string.IsNullOrWhiteSpace(substitutedDrugName) ? substitutedDrugName.Trim() : OriginalMedicationName;
        BatchNumber = batchNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        LotNumber = lotNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        ExpiryDate = expiryDate;
        QuantityDispensed = quantityDispensed;
        PharmacistId = pharmacistId;
        DispensedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PharmacyOrderId { get; private set; }

    public string OriginalMedicationName { get; private set; }

    public string? SubstitutedDrugName { get; private set; }

    public string DispensedMedicationName { get; private set; }

    public string BatchNumber { get; private set; }

    public string LotNumber { get; private set; }

    public DateTimeOffset ExpiryDate { get; private set; }

    public int QuantityDispensed { get; private set; }

    public Guid PharmacistId { get; private set; }

    public DateTimeOffset DispensedAt { get; private set; }
}

public sealed class PatientHandoverRecord
{
    private PatientHandoverRecord()
    {
        RecipientName = string.Empty;
    }

    public PatientHandoverRecord(Guid pharmacyOrderId, string recipientName, string? counselingNotes, Guid pharmacistId)
    {
        Id = Guid.NewGuid();
        PharmacyOrderId = pharmacyOrderId;
        RecipientName = recipientName?.Trim() ?? "Self Patient";
        CounselingNotes = counselingNotes?.Trim() ?? "Medication administration instructions counseled and verified.";
        PharmacistId = pharmacistId;
        HandedOverAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PharmacyOrderId { get; private set; }

    public string RecipientName { get; private set; }

    public string? CounselingNotes { get; private set; }

    public Guid PharmacistId { get; private set; }

    public DateTimeOffset HandedOverAt { get; private set; }
}

public sealed class PharmacyTimelineEvent
{
    private PharmacyTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public PharmacyTimelineEvent(Guid pharmacyOrderId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        PharmacyOrderId = pharmacyOrderId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PharmacyOrderId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditPharmacyChange
{
    private AuditPharmacyChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditPharmacyChange(
        string entityType,
        Guid entityId,
        string fieldName,
        string? oldValue,
        string? newValue,
        string changedBy,
        string? reason = null,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType?.Trim() ?? "PharmacyOrder";
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? string.Empty;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedBy = changedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        TenantId = tenantId;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public string FieldName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; }

    public string? Reason { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}

public sealed class PharmacyOutboxMessage
{
    private PharmacyOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public PharmacyOutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "PHARMACY_EVENT";
        PayloadJson = payloadJson;
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EventType { get; private set; }

    public string PayloadJson { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
