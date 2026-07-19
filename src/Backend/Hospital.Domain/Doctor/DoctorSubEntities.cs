namespace Hospital.Domain.Doctor;

public sealed class DoctorSpecialty
{
    private DoctorSpecialty()
    {
    }

    public DoctorSpecialty(Guid doctorProfileId, Guid medicalSpecialtyId, bool isPrimary = false)
    {
        Id = Guid.NewGuid();
        DoctorProfileId = doctorProfileId;
        MedicalSpecialtyId = medicalSpecialtyId;
        IsPrimary = isPrimary;
        AssignedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public Guid MedicalSpecialtyId { get; private set; }

    public bool IsPrimary { get; private set; }

    public DateTimeOffset AssignedAt { get; private set; }
}

public sealed class DoctorPrivilege
{
    private readonly List<DoctorPrivilegeVersion> versions = [];

    private DoctorPrivilege()
    {
        PrivilegeCode = string.Empty;
        GrantedBy = string.Empty;
    }

    public DoctorPrivilege(Guid doctorProfileId, string privilegeCode, string grantedBy, string? reason = null)
    {
        Id = Guid.NewGuid();
        DoctorProfileId = doctorProfileId;
        PrivilegeCode = privilegeCode?.Trim().ToUpperInvariant() ?? "OPD_CONSULTATION";
        GrantedBy = grantedBy?.Trim() ?? "CREDENTIALING_COMMITTEE";
        IsActive = true;
        GrantedAt = DateTimeOffset.UtcNow;

        AddVersion(true, grantedBy, reason);
    }

    public Guid Id { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public string PrivilegeCode { get; private set; }

    public string GrantedBy { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset GrantedAt { get; private set; }

    public IReadOnlyCollection<DoctorPrivilegeVersion> Versions => versions.AsReadOnly();

    public void AddVersion(bool isActive, string? updatedBy = null, string? reason = null)
    {
        IsActive = isActive;
        versions.Add(new DoctorPrivilegeVersion(Id, isActive, updatedBy, reason));
    }
}

public sealed class DoctorPrivilegeVersion
{
    private DoctorPrivilegeVersion()
    {
        UpdatedBy = string.Empty;
    }

    public DoctorPrivilegeVersion(Guid privilegeId, bool isActive, string? updatedBy = null, string? reason = null)
    {
        Id = Guid.NewGuid();
        PrivilegeId = privilegeId;
        IsActive = isActive;
        UpdatedBy = updatedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        EffectiveFrom = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PrivilegeId { get; private set; }

    public bool IsActive { get; private set; }

    public string UpdatedBy { get; private set; }

    public string? Reason { get; private set; }

    public DateTimeOffset EffectiveFrom { get; private set; }
}

public sealed class DoctorCertification
{
    private DoctorCertification()
    {
        CertificationType = string.Empty;
        CertificationNumber = string.Empty;
        IssuingBody = string.Empty;
    }

    public DoctorCertification(
        Guid doctorProfileId,
        string certificationType,
        string certificationNumber,
        string issuingBody,
        DateTimeOffset expiryDate)
    {
        Id = Guid.NewGuid();
        DoctorProfileId = doctorProfileId;
        CertificationType = certificationType?.Trim().ToUpperInvariant() ?? "BOARD_CERTIFICATION";
        CertificationNumber = certificationNumber?.Trim() ?? string.Empty;
        IssuingBody = issuingBody?.Trim() ?? string.Empty;
        ExpiryDate = expiryDate;
        IsVerified = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public string CertificationType { get; private set; }

    public string CertificationNumber { get; private set; }

    public string IssuingBody { get; private set; }

    public DateTimeOffset ExpiryDate { get; private set; }

    public bool IsVerified { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public bool IsExpired => DateTimeOffset.UtcNow > ExpiryDate;
}

public sealed class DoctorFacilityAssignment
{
    private DoctorFacilityAssignment()
    {
    }

    public DoctorFacilityAssignment(Guid doctorProfileId, Guid clinicId, string? clinicName, DateTimeOffset effectiveFrom)
    {
        Id = Guid.NewGuid();
        DoctorProfileId = doctorProfileId;
        ClinicId = clinicId;
        ClinicName = clinicName?.Trim();
        EffectiveFrom = effectiveFrom;
        IsActive = true;
    }

    public Guid Id { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public Guid ClinicId { get; private set; }

    public string? ClinicName { get; private set; }

    public DateTimeOffset EffectiveFrom { get; private set; }

    public DateTimeOffset? EffectiveTo { get; private set; }

    public bool IsActive { get; private set; }
}

public sealed class DoctorTimelineEvent
{
    private DoctorTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public DoctorTimelineEvent(Guid doctorProfileId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        DoctorProfileId = doctorProfileId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditDoctorChange
{
    private AuditDoctorChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditDoctorChange(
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
        EntityType = entityType?.Trim() ?? "DoctorProfile";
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

public sealed class DoctorOutboxMessage
{
    private DoctorOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public DoctorOutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "DOCTOR_EVENT";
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
