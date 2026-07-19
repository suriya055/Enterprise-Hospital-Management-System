using Hospital.Domain.Doctor.Common;
using Hospital.Domain.Doctor.ValueObjects;
using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.Doctor;

public sealed class DoctorProfile : MasterEntity
{
    private readonly List<DoctorSpecialty> specialties = [];
    private readonly List<DoctorPrivilege> privileges = [];
    private readonly List<DoctorCertification> certifications = [];
    private readonly List<DoctorFacilityAssignment> facilityAssignments = [];
    private readonly List<DoctorTimelineEvent> timelineEvents = [];

    private DoctorProfile()
    {
        DoctorCode = string.Empty;
        MedicalCouncilRegistrationNumber = string.Empty;
        LicensingBoard = string.Empty;
        CredentialStatus = DoctorCredentialStatus.Pending;
    }

    public DoctorProfile(
        Guid employeeId,
        string doctorCode,
        string medicalCouncilRegistrationNumber,
        string licensingBoard,
        Guid primarySpecialtyId,
        decimal opdFee = 100.00m,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), doctorCode, $"Doctor Profile for Employee {employeeId}", "Doctor Medical Practice Record", 0, tenantId)
    {
        EmployeeId = employeeId;
        DoctorCode = string.IsNullOrWhiteSpace(doctorCode) ? throw new ArgumentException("Doctor code cannot be empty.", nameof(doctorCode)) : doctorCode.Trim().ToUpperInvariant();
        MedicalCouncilRegistrationNumber = string.IsNullOrWhiteSpace(medicalCouncilRegistrationNumber) ? throw new ArgumentException("Registration number cannot be empty.", nameof(medicalCouncilRegistrationNumber)) : medicalCouncilRegistrationNumber.Trim();
        LicensingBoard = string.IsNullOrWhiteSpace(licensingBoard) ? throw new ArgumentException("Licensing board cannot be empty.", nameof(licensingBoard)) : licensingBoard.Trim();
        PrimarySpecialtyId = primarySpecialtyId;
        OpdConsultationFee = opdFee;
        CredentialStatus = DoctorCredentialStatus.Pending;

        AddSpecialty(primarySpecialtyId, isPrimary: true);
        AddTimelineEvent("DOCTOR_PROFILE_CREATED", $"Doctor profile created for Employee {employeeId} in Pending credential status.");
    }

    public Guid EmployeeId { get; private set; }

    public string DoctorCode { get; private set; }

    public string MedicalCouncilRegistrationNumber { get; private set; }

    public string LicensingBoard { get; private set; }

    public Guid PrimarySpecialtyId { get; private set; }

    public decimal OpdConsultationFee { get; private set; }

    public decimal FollowUpConsultationFee { get; private set; } = 50.00m;

    public int DefaultSlotDurationMinutes { get; private set; } = 15;

    public int MaxDailyAppointments { get; private set; } = 30;

    public DoctorCredentialStatus CredentialStatus { get; private set; }

    public IReadOnlyCollection<DoctorSpecialty> Specialties => specialties.AsReadOnly();

    public IReadOnlyCollection<DoctorPrivilege> Privileges => privileges.AsReadOnly();

    public IReadOnlyCollection<DoctorCertification> Certifications => certifications.AsReadOnly();

    public IReadOnlyCollection<DoctorFacilityAssignment> FacilityAssignments => facilityAssignments.AsReadOnly();

    public IReadOnlyCollection<DoctorTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void TransitionCredentialStatus(DoctorCredentialStatus newStatus, string? reason = null, string? updatedBy = null)
    {
        DoctorCredentialStatusStateMachine.ValidateTransition(CredentialStatus, newStatus);
        DoctorCredentialStatus oldStatus = CredentialStatus;
        CredentialStatus = newStatus;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent("CREDENTIAL_STATUS_CHANGED", $"Status changed from {oldStatus} to {newStatus}. Reason: {reason ?? "N/A"}", updatedBy);
    }

    public void AddSpecialty(Guid specialtyId, bool isPrimary = false)
    {
        var spec = new DoctorSpecialty(Id, specialtyId, isPrimary);
        specialties.Add(spec);

        AddTimelineEvent("SPECIALTY_ADDED", $"Assigned medical specialty {specialtyId} (Primary: {isPrimary}).");
    }

    public void GrantPrivilege(string privilegeCode, string grantedBy, string? reason = null)
    {
        var priv = new DoctorPrivilege(Id, privilegeCode, grantedBy, reason);
        privileges.Add(priv);

        AddTimelineEvent("PRIVILEGE_GRANTED", $"Granted clinical privilege '{privilegeCode}' by {grantedBy}.", grantedBy);
    }

    public void AddCertification(string certificationType, string certificationNumber, string issuingBody, DateTimeOffset expiryDate)
    {
        var cert = new DoctorCertification(Id, certificationType, certificationNumber, issuingBody, expiryDate);
        certifications.Add(cert);

        AddTimelineEvent("CERTIFICATION_ADDED", $"Registered {certificationType} #{certificationNumber} expiring {expiryDate:yyyy-MM-dd}.");
    }

    public void AssignFacility(Guid clinicId, string? clinicName, DateTimeOffset effectiveFrom)
    {
        var fac = new DoctorFacilityAssignment(Id, clinicId, clinicName, effectiveFrom);
        facilityAssignments.Add(fac);

        AddTimelineEvent("FACILITY_ASSIGNED", $"Assigned practice clinic {clinicName ?? clinicId.ToString()}.");
    }

    public void UpdateFees(decimal opdFee, decimal followUpFee, string? updatedBy = null)
    {
        OpdConsultationFee = opdFee;
        FollowUpConsultationFee = followUpFee;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent("FEE_SCHEDULE_UPDATED", $"Updated OPD Fee to {opdFee:C} and Follow-up Fee to {followUpFee:C}.", updatedBy);
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new DoctorTimelineEvent(Id, eventCode, description, performedBy));
    }
}
