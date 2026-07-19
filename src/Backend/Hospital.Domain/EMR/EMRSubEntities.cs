using Hospital.Domain.EMR.Common;

namespace Hospital.Domain.EMR;

public sealed class VitalSign
{
    private VitalSign()
    {
    }

    public VitalSign(
        Guid encounterId,
        decimal temperatureCelsius,
        int systolicBp,
        int diastolicBp,
        int heartRateBpm,
        int respiratoryRateBpm,
        decimal oxygenSaturationSpo2)
    {
        Id = Guid.NewGuid();
        EncounterId = encounterId;
        TemperatureCelsius = temperatureCelsius;
        SystolicBp = systolicBp;
        DiastolicBp = diastolicBp;
        HeartRateBpm = heartRateBpm;
        RespiratoryRateBpm = respiratoryRateBpm;
        OxygenSaturationSpo2 = oxygenSaturationSpo2;
        RecordedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EncounterId { get; private set; }

    public decimal TemperatureCelsius { get; private set; }

    public int SystolicBp { get; private set; }

    public int DiastolicBp { get; private set; }

    public int HeartRateBpm { get; private set; }

    public int RespiratoryRateBpm { get; private set; }

    public decimal OxygenSaturationSpo2 { get; private set; }

    public DateTimeOffset RecordedAt { get; private set; }
}

public sealed class EncounterDiagnosis
{
    private EncounterDiagnosis()
    {
        Icd10Code = string.Empty;
        Description = string.Empty;
    }

    public EncounterDiagnosis(
        Guid encounterId,
        Guid icd10CodeId,
        string icd10Code,
        string description,
        bool isPrimary = false,
        DiagnosisType type = DiagnosisType.Final,
        DiagnosisCertainty certainty = DiagnosisCertainty.Confirmed)
    {
        Id = Guid.NewGuid();
        EncounterId = encounterId;
        Icd10CodeId = icd10CodeId;
        Icd10Code = icd10Code?.Trim().ToUpperInvariant() ?? string.Empty;
        Description = description?.Trim() ?? string.Empty;
        IsPrimary = isPrimary;
        Type = type;
        Certainty = certainty;
        DiagnosedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EncounterId { get; private set; }

    public Guid Icd10CodeId { get; private set; }

    public string Icd10Code { get; private set; }

    public string Description { get; private set; }

    public bool IsPrimary { get; private set; }

    public DiagnosisType Type { get; private set; }

    public DiagnosisCertainty Certainty { get; private set; }

    public DateTimeOffset DiagnosedAt { get; private set; }
}

public sealed class Prescription
{
    private Prescription()
    {
        MedicationName = string.Empty;
        Dosage = string.Empty;
        Frequency = string.Empty;
    }

    public Prescription(
        Guid encounterId,
        Guid doctorProfileId,
        Guid patientId,
        string medicationName,
        string dosage,
        string frequency,
        int durationDays,
        string? instructions = null)
    {
        Id = Guid.NewGuid();
        EncounterId = encounterId;
        DoctorProfileId = doctorProfileId;
        PatientId = patientId;
        MedicationName = medicationName?.Trim() ?? string.Empty;
        Dosage = dosage?.Trim() ?? string.Empty;
        Frequency = frequency?.Trim() ?? string.Empty;
        DurationDays = durationDays;
        Instructions = instructions?.Trim();
        PrescribedAt = DateTimeOffset.UtcNow;
        IsDispensed = false;
    }

    public Guid Id { get; private set; }

    public Guid EncounterId { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public Guid PatientId { get; private set; }

    public string MedicationName { get; private set; }

    public string Dosage { get; private set; }

    public string Frequency { get; private set; }

    public int DurationDays { get; private set; }

    public string? Instructions { get; private set; }

    public DateTimeOffset PrescribedAt { get; private set; }

    public bool IsDispensed { get; private set; }

    public void MarkDispensed()
    {
        IsDispensed = true;
    }
}

public sealed class MedicalOrder
{
    private MedicalOrder()
    {
        OrderType = string.Empty;
        TestOrProcedureName = string.Empty;
        Status = OrderStatus.Requested;
    }

    public MedicalOrder(
        Guid encounterId,
        Guid patientId,
        Guid doctorProfileId,
        string orderType,
        string testOrProcedureName,
        string? clinicalNotes = null)
    {
        Id = Guid.NewGuid();
        EncounterId = encounterId;
        PatientId = patientId;
        DoctorProfileId = doctorProfileId;
        OrderType = orderType?.Trim().ToUpperInvariant() ?? "LABORATORY";
        TestOrProcedureName = testOrProcedureName?.Trim() ?? string.Empty;
        ClinicalNotes = clinicalNotes?.Trim();
        Status = OrderStatus.Requested;
        OrderedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EncounterId { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public string OrderType { get; private set; }

    public string TestOrProcedureName { get; private set; }

    public string? ClinicalNotes { get; private set; }

    public OrderStatus Status { get; private set; }

    public DateTimeOffset OrderedAt { get; private set; }

    public void UpdateStatus(OrderStatus status)
    {
        Status = status;
    }
}

public sealed class EncounterAmendment
{
    private EncounterAmendment()
    {
        AmendmentReason = string.Empty;
        AmendedContent = string.Empty;
        AmendedBy = string.Empty;
    }

    public EncounterAmendment(Guid encounterId, string amendmentReason, string amendedContent, string amendedBy)
    {
        Id = Guid.NewGuid();
        EncounterId = encounterId;
        AmendmentReason = amendmentReason?.Trim() ?? "Correction";
        AmendedContent = amendedContent?.Trim() ?? string.Empty;
        AmendedBy = amendedBy?.Trim() ?? "DOCTOR";
        AmendedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EncounterId { get; private set; }

    public string AmendmentReason { get; private set; }

    public string AmendedContent { get; private set; }

    public string AmendedBy { get; private set; }

    public DateTimeOffset AmendedAt { get; private set; }
}

public sealed class EncounterTimelineEvent
{
    private EncounterTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public EncounterTimelineEvent(Guid encounterId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        EncounterId = encounterId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EncounterId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditEncounterChange
{
    private AuditEncounterChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditEncounterChange(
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
        EntityType = entityType?.Trim() ?? "ClinicalEncounter";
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

public sealed class EMROutboxMessage
{
    private EMROutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public EMROutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "EMR_EVENT";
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
