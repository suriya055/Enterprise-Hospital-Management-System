namespace Hospital.Domain.Patient;

public sealed class PatientIdentifier
{
    private PatientIdentifier()
    {
        IdentifierType = string.Empty;
        IdentifierValue = string.Empty;
        IssuingAuthority = string.Empty;
    }

    public PatientIdentifier(
        Guid patientId,
        string identifierType,
        string identifierValue,
        string issuingAuthority,
        bool isPrimary = false)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        IdentifierType = identifierType?.Trim().ToUpperInvariant() ?? "MRN";
        IdentifierValue = identifierValue?.Trim() ?? string.Empty;
        IssuingAuthority = issuingAuthority?.Trim() ?? "SYSTEM";
        IsPrimary = isPrimary;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public string IdentifierType { get; private set; }

    public string IdentifierValue { get; private set; }

    public string IssuingAuthority { get; private set; }

    public bool IsPrimary { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
}

public sealed class PatientRegistrationHistory
{
    private PatientRegistrationHistory()
    {
    }

    public PatientRegistrationHistory(
        Guid patientId,
        Guid facilityId,
        Guid? registrarEmployeeId,
        string? encounterType)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        FacilityId = facilityId;
        RegistrarEmployeeId = registrarEmployeeId;
        EncounterType = encounterType?.Trim() ?? "OUTPATIENT";
        RegisteredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid FacilityId { get; private set; }

    public Guid? RegistrarEmployeeId { get; private set; }

    public string? EncounterType { get; private set; }

    public DateTimeOffset RegisteredAt { get; private set; }
}

public sealed class PatientRelationship
{
    private PatientRelationship()
    {
        RelationshipType = string.Empty;
        RelatedPersonName = string.Empty;
    }

    public PatientRelationship(
        Guid patientId,
        string relationshipType,
        string relatedPersonName,
        string? contactPhone,
        bool isDependent = false)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        RelationshipType = relationshipType?.Trim().ToUpperInvariant() ?? "NEXT_OF_KIN";
        RelatedPersonName = relatedPersonName?.Trim() ?? string.Empty;
        ContactPhone = contactPhone?.Trim();
        IsDependent = isDependent;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public string RelationshipType { get; private set; }

    public string RelatedPersonName { get; private set; }

    public string? ContactPhone { get; private set; }

    public bool IsDependent { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
}

public sealed class PatientConsent
{
    private readonly List<PatientConsentVersion> versions = [];

    private PatientConsent()
    {
        ConsentType = string.Empty;
    }

    public PatientConsent(
        Guid patientId,
        string consentType,
        bool isGranted,
        string? grantedBy = null,
        string? notes = null)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        ConsentType = consentType?.Trim().ToUpperInvariant() ?? "GENERAL";
        IsGranted = isGranted;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddVersion(isGranted, grantedBy, notes);
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public string ConsentType { get; private set; }

    public bool IsGranted { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public IReadOnlyCollection<PatientConsentVersion> Versions => versions.AsReadOnly();

    public void AddVersion(bool isGranted, string? updatedBy = null, string? notes = null)
    {
        IsGranted = isGranted;
        UpdatedAt = DateTimeOffset.UtcNow;
        versions.Add(new PatientConsentVersion(Id, isGranted, updatedBy, notes));
    }
}

public sealed class PatientConsentVersion
{
    private PatientConsentVersion()
    {
        UpdatedBy = "SYSTEM";
    }

    public PatientConsentVersion(
        Guid consentId,
        bool isGranted,
        string? updatedBy = null,
        string? notes = null)
    {
        Id = Guid.NewGuid();
        ConsentId = consentId;
        IsGranted = isGranted;
        UpdatedBy = updatedBy?.Trim() ?? "SYSTEM";
        Notes = notes?.Trim();
        EffectiveFrom = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid ConsentId { get; private set; }

    public bool IsGranted { get; private set; }

    public string UpdatedBy { get; private set; }

    public string? Notes { get; private set; }

    public DateTimeOffset EffectiveFrom { get; private set; }
}

public sealed class PatientMergeLog
{
    private PatientMergeLog()
    {
        ApprovedBy = string.Empty;
        Reason = string.Empty;
    }

    public PatientMergeLog(
        Guid primaryPatientId,
        Guid targetPatientId,
        string approvedBy,
        string reason,
        string? historySnapshotJson = null)
    {
        Id = Guid.NewGuid();
        PrimaryPatientId = primaryPatientId;
        TargetPatientId = targetPatientId;
        ApprovedBy = approvedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim() ?? "Patient Record Merge";
        HistorySnapshotJson = historySnapshotJson;
        MergedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PrimaryPatientId { get; private set; }

    public Guid TargetPatientId { get; private set; }

    public string ApprovedBy { get; private set; }

    public string Reason { get; private set; }

    public string? HistorySnapshotJson { get; private set; }

    public DateTimeOffset MergedAt { get; private set; }
}

public sealed class PatientTimelineEvent
{
    private PatientTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public PatientTimelineEvent(
        Guid patientId,
        string eventCode,
        string description,
        string? performedBy = null)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditPatientChange
{
    private AuditPatientChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditPatientChange(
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
        EntityType = entityType?.Trim() ?? "Patient";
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

public sealed class PatientOutboxMessage
{
    private PatientOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public PatientOutboxMessage(
        string eventType,
        string payloadJson,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "PATIENT_EVENT";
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
