using Hospital.Domain.Patient.Common;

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

public sealed class EmergencyContact
{
    private EmergencyContact()
    {
        Name = string.Empty;
        Relationship = string.Empty;
        Phone = string.Empty;
    }

    public EmergencyContact(
        Guid patientId,
        string name,
        string relationship,
        string phone,
        string? address = null,
        int priority = 1,
        bool isNextOfKin = false)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Name = name?.Trim() ?? string.Empty;
        Relationship = relationship?.Trim().ToUpperInvariant() ?? "EMERGENCY_CONTACT";
        Phone = phone?.Trim() ?? string.Empty;
        Address = address?.Trim();
        Priority = priority;
        IsNextOfKin = isNextOfKin;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public string Name { get; private set; }

    public string Relationship { get; private set; }

    public string Phone { get; private set; }

    public string? Address { get; private set; }

    public int Priority { get; private set; }

    public bool IsNextOfKin { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
}

public sealed class PatientInsurance
{
    private PatientInsurance()
    {
        ProviderName = string.Empty;
        PolicyNumber = string.Empty;
        Status = "ACTIVE";
    }

    public PatientInsurance(
        Guid patientId,
        string providerName,
        string policyNumber,
        string? groupNumber,
        decimal coveragePercentage,
        DateTimeOffset startDate,
        DateTimeOffset? endDate,
        bool isPrimary = true,
        string? status = "ACTIVE")
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        ProviderName = providerName?.Trim() ?? string.Empty;
        PolicyNumber = policyNumber?.Trim() ?? string.Empty;
        GroupNumber = groupNumber?.Trim();
        CoveragePercentage = coveragePercentage;
        StartDate = startDate;
        EndDate = endDate;
        IsPrimary = isPrimary;
        Status = status?.Trim().ToUpperInvariant() ?? "ACTIVE";
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public string ProviderName { get; private set; }

    public string PolicyNumber { get; private set; }

    public string? GroupNumber { get; private set; }

    public decimal CoveragePercentage { get; private set; }

    public DateTimeOffset StartDate { get; private set; }

    public DateTimeOffset? EndDate { get; private set; }

    public bool IsPrimary { get; private set; }

    public string Status { get; private set; }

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
        string? notes = null,
        DateTimeOffset? expirationDate = null)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        ConsentType = consentType?.Trim().ToUpperInvariant() ?? "GENERAL";
        IsGranted = isGranted;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddVersion(isGranted, grantedBy, notes, expirationDate);
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public string ConsentType { get; private set; }

    public bool IsGranted { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public IReadOnlyCollection<PatientConsentVersion> Versions => versions.AsReadOnly();

    public void AddVersion(bool isGranted, string? updatedBy = null, string? notes = null, DateTimeOffset? expirationDate = null)
    {
        IsGranted = isGranted;
        UpdatedAt = DateTimeOffset.UtcNow;
        int nextVersion = versions.Count + 1;
        versions.Add(new PatientConsentVersion(Id, nextVersion, isGranted, updatedBy, notes, expirationDate));
    }

    public void Revoke(string revokedBy, string? reason = null)
    {
        IsGranted = false;
        UpdatedAt = DateTimeOffset.UtcNow;
        int nextVersion = versions.Count + 1;
        var version = new PatientConsentVersion(Id, nextVersion, isGranted: false, updatedBy: revokedBy, notes: reason);
        version.MarkRevoked(revokedBy, reason);
        versions.Add(version);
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
        int versionNumber,
        bool isGranted,
        string? updatedBy = null,
        string? notes = null,
        DateTimeOffset? expirationDate = null)
    {
        Id = Guid.NewGuid();
        ConsentId = consentId;
        VersionNumber = versionNumber;
        IsGranted = isGranted;
        UpdatedBy = updatedBy?.Trim() ?? "SYSTEM";
        Notes = notes?.Trim();
        EffectiveFrom = DateTimeOffset.UtcNow;
        ExpirationDate = expirationDate;
    }

    public Guid Id { get; private set; }

    public Guid ConsentId { get; private set; }

    public int VersionNumber { get; private set; }

    public bool IsGranted { get; private set; }

    public string UpdatedBy { get; private set; }

    public string? Notes { get; private set; }

    public DateTimeOffset EffectiveFrom { get; private set; }

    public DateTimeOffset? ExpirationDate { get; private set; }

    public string? RevokedBy { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public void MarkRevoked(string revokedBy, string? reason)
    {
        RevokedBy = revokedBy;
        RevokedAt = DateTimeOffset.UtcNow;
        Notes = string.IsNullOrWhiteSpace(Notes) ? $"Revoked: {reason}" : $"{Notes} | Revoked: {reason}";
    }
}

public sealed class PatientTimelineEvent
{
    private PatientTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
        CorrelationId = string.Empty;
        Workstation = string.Empty;
        Module = "Patient";
    }

    public PatientTimelineEvent(
        Guid patientId,
        PatientTimelineCategory category,
        string eventCode,
        string description,
        string? performedBy = null,
        string? correlationId = null,
        string? workstation = null,
        string? module = "Patient")
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Category = category;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        CorrelationId = correlationId?.Trim() ?? Guid.NewGuid().ToString("N");
        Workstation = workstation?.Trim() ?? Environment.MachineName;
        Module = module?.Trim() ?? "Patient";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public PatientTimelineCategory Category { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public string CorrelationId { get; private set; }

    public string Workstation { get; private set; }

    public string Module { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class PatientClinicalProfile
{
    private PatientClinicalProfile()
    {
        BloodGroup = "UNKNOWN";
        Allergies = string.Empty;
        MedicalAlerts = string.Empty;
        ChronicConditions = string.Empty;
        HighRiskFlags = string.Empty;
        LastUpdatedBy = "SYSTEM";
    }

    public PatientClinicalProfile(
        Guid patientId,
        string? bloodGroup = "UNKNOWN",
        string? allergies = null,
        string? medicalAlerts = null,
        string? chronicConditions = null,
        string? highRiskFlags = null,
        string? updatedBy = null)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        BloodGroup = bloodGroup?.Trim().ToUpperInvariant() ?? "UNKNOWN";
        Allergies = allergies?.Trim() ?? string.Empty;
        MedicalAlerts = medicalAlerts?.Trim() ?? string.Empty;
        ChronicConditions = chronicConditions?.Trim() ?? string.Empty;
        HighRiskFlags = highRiskFlags?.Trim() ?? string.Empty;
        LastUpdatedBy = updatedBy?.Trim() ?? "SYSTEM";
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public string BloodGroup { get; private set; }

    public string Allergies { get; private set; }

    public string MedicalAlerts { get; private set; }

    public string ChronicConditions { get; private set; }

    public string HighRiskFlags { get; private set; }

    public string LastUpdatedBy { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public void UpdateProfile(
        string? bloodGroup,
        string? allergies,
        string? medicalAlerts,
        string? chronicConditions,
        string? highRiskFlags,
        string updatedBy)
    {
        BloodGroup = bloodGroup?.Trim().ToUpperInvariant() ?? BloodGroup;
        Allergies = allergies?.Trim() ?? Allergies;
        MedicalAlerts = medicalAlerts?.Trim() ?? MedicalAlerts;
        ChronicConditions = chronicConditions?.Trim() ?? ChronicConditions;
        HighRiskFlags = highRiskFlags?.Trim() ?? HighRiskFlags;
        LastUpdatedBy = updatedBy?.Trim() ?? "SYSTEM";
        UpdatedAt = DateTimeOffset.UtcNow;
    }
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
