using Hospital.Domain.MasterData.Common;
using Hospital.Domain.Patient.Common;

namespace Hospital.Domain.Patient;

public sealed class Patient : MasterEntity
{
    private readonly List<PatientIdentifier> identifiers = [];
    private readonly List<EmergencyContact> emergencyContacts = [];
    private readonly List<PatientInsurance> insurancePolicies = [];
    private readonly List<PatientConsent> consents = [];
    private readonly List<PatientTimelineEvent> timelineEvents = [];
    private readonly List<PatientRegistrationHistory> registrationHistories = [];

    private Patient()
    {
        Mrn = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        Gender = "UNSPECIFIED";
        Status = PatientStatus.Draft;
    }

    public Patient(
        string mrn,
        string firstName,
        string lastName,
        string? middleName,
        string gender,
        DateTimeOffset dateOfBirth,
        string? nationalId = null,
        string? phone = null,
        string? email = null,
        string? streetAddress = null,
        string? city = null,
        string? postalCode = null,
        Guid? primaryDoctorId = null,
        Guid? facilityId = null,
        Guid? tenantId = null,
        string? registeredBy = null)
        : base(Guid.NewGuid(), mrn, $"{firstName} {lastName}".Trim(), "Patient Master Record", 0, tenantId)
    {
        Mrn = string.IsNullOrWhiteSpace(mrn) ? throw new ArgumentException("MRN cannot be empty.", nameof(mrn)) : mrn.Trim().ToUpperInvariant();
        FirstName = string.IsNullOrWhiteSpace(firstName) ? throw new ArgumentException("First name cannot be empty.", nameof(firstName)) : firstName.Trim();
        LastName = string.IsNullOrWhiteSpace(lastName) ? throw new ArgumentException("Last name cannot be empty.", nameof(lastName)) : lastName.Trim();
        MiddleName = middleName?.Trim();
        Gender = string.IsNullOrWhiteSpace(gender) ? "UNSPECIFIED" : gender.Trim().ToUpperInvariant();
        DateOfBirth = dateOfBirth;
        NationalId = nationalId?.Trim();
        Phone = phone?.Trim();
        Email = email?.Trim();
        StreetAddress = streetAddress?.Trim();
        City = city?.Trim();
        PostalCode = postalCode?.Trim();
        PrimaryDoctorId = primaryDoctorId;
        OriginalFacilityId = facilityId;
        Status = PatientStatus.Registered;

        AddIdentifier("MRN", Mrn, "SYSTEM", isPrimary: true);
        if (!string.IsNullOrWhiteSpace(NationalId))
        {
            AddIdentifier("NATIONAL_ID", NationalId, "GOVERNMENT", isPrimary: false);
        }

        ClinicalProfile = new PatientClinicalProfile(Id, updatedBy: registeredBy);

        AddTimelineEvent(
            PatientTimelineCategory.PatientRegistered,
            "PATIENT_REGISTERED",
            $"Patient record for {FullName} registered with MRN {Mrn}.",
            performedBy: registeredBy);
    }

    public string Mrn { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string? MiddleName { get; private set; }

    public string FullName => string.IsNullOrWhiteSpace(MiddleName) ? $"{FirstName} {LastName}" : $"{FirstName} {MiddleName} {LastName}";

    public string Gender { get; private set; }

    public DateTimeOffset DateOfBirth { get; private set; }

    public string? NationalId { get; private set; }

    public string? Phone { get; private set; }

    public string? Email { get; private set; }

    public string? StreetAddress { get; private set; }

    public string? City { get; private set; }

    public string? PostalCode { get; private set; }

    public Guid? PrimaryDoctorId { get; private set; }

    public Guid? OriginalFacilityId { get; private set; }

    public PatientStatus Status { get; private set; }

    public bool IsConfidential { get; private set; }

    public bool IsMerged => Status == PatientStatus.Merged;

    public Guid? MergedIntoPatientId { get; private set; }

    public PatientClinicalProfile ClinicalProfile { get; private set; } = null!;

    public IReadOnlyCollection<PatientIdentifier> Identifiers => identifiers.AsReadOnly();

    public IReadOnlyCollection<EmergencyContact> EmergencyContacts => emergencyContacts.AsReadOnly();

    public IReadOnlyCollection<PatientInsurance> InsurancePolicies => insurancePolicies.AsReadOnly();

    public IReadOnlyCollection<PatientConsent> Consents => consents.AsReadOnly();

    public IReadOnlyCollection<PatientTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public IReadOnlyCollection<PatientRegistrationHistory> RegistrationHistories => registrationHistories.AsReadOnly();

    public void UpdateDemographics(
        string firstName,
        string lastName,
        string? middleName,
        string gender,
        DateTimeOffset dateOfBirth,
        string? phone,
        string? email,
        string? streetAddress,
        string? city,
        string? postalCode,
        bool isConfidential,
        string updatedBy,
        string reason)
    {
        FirstName = string.IsNullOrWhiteSpace(firstName) ? FirstName : firstName.Trim();
        LastName = string.IsNullOrWhiteSpace(lastName) ? LastName : lastName.Trim();
        MiddleName = middleName?.Trim();
        Gender = string.IsNullOrWhiteSpace(gender) ? Gender : gender.Trim().ToUpperInvariant();
        DateOfBirth = dateOfBirth;
        Phone = phone?.Trim();
        Email = email?.Trim();
        StreetAddress = streetAddress?.Trim();
        City = city?.Trim();
        PostalCode = postalCode?.Trim();
        IsConfidential = isConfidential;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent(
            PatientTimelineCategory.PatientUpdated,
            "DEMOGRAPHICS_UPDATED",
            $"Updated patient demographics. Reason: {reason}",
            performedBy: updatedBy);
    }

    public void AddEmergencyContact(string name, string relationship, string phone, string? address = null, int priority = 1, bool isNextOfKin = false)
    {
        var contact = new EmergencyContact(Id, name, relationship, phone, address, priority, isNextOfKin);
        emergencyContacts.Add(contact);

        AddTimelineEvent(
            PatientTimelineCategory.EmergencyContactAdded,
            "EMERGENCY_CONTACT_ADDED",
            $"Added emergency contact '{name}' ({relationship}).");
    }

    public void AddInsurancePolicy(string providerName, string policyNumber, string? groupNumber, decimal coveragePercentage, DateTimeOffset startDate, DateTimeOffset? endDate, bool isPrimary = true)
    {
        var policy = new PatientInsurance(Id, providerName, policyNumber, groupNumber, coveragePercentage, startDate, endDate, isPrimary);
        insurancePolicies.Add(policy);

        AddTimelineEvent(
            PatientTimelineCategory.InsuranceChanged,
            "INSURANCE_POLICY_ADDED",
            $"Added insurance policy '{providerName}' Policy #{policyNumber}.");
    }

    public void UpdateClinicalProfile(string? bloodGroup, string? allergies, string? medicalAlerts, string? chronicConditions, string? highRiskFlags, string updatedBy)
    {
        if (ClinicalProfile == null)
        {
            ClinicalProfile = new PatientClinicalProfile(Id, bloodGroup, allergies, medicalAlerts, chronicConditions, highRiskFlags, updatedBy);
        }
        else
        {
            ClinicalProfile.UpdateProfile(bloodGroup, allergies, medicalAlerts, chronicConditions, highRiskFlags, updatedBy);
        }

        AddTimelineEvent(
            PatientTimelineCategory.ClinicalAlertsUpdated,
            "CLINICAL_PROFILE_UPDATED",
            "Updated patient clinical profile & alerts.",
            performedBy: updatedBy);
    }

    public void TransitionStatus(PatientStatus newStatus, string? reason = null, string? updatedBy = null)
    {
        PatientStatusStateMachine.ValidateTransition(Status, newStatus);
        PatientStatus oldStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent(
            PatientTimelineCategory.StatusChanged,
            "STATUS_CHANGED",
            $"Status changed from {oldStatus} to {newStatus}. Reason: {reason ?? "N/A"}",
            performedBy: updatedBy);
    }

    public void AddIdentifier(string identifierType, string identifierValue, string issuingAuthority, bool isPrimary = false)
    {
        var id = new PatientIdentifier(Id, identifierType, identifierValue, issuingAuthority, isPrimary);
        identifiers.Add(id);

        AddTimelineEvent(
            PatientTimelineCategory.PatientUpdated,
            "IDENTIFIER_ADDED",
            $"Added {identifierType} Identifier: {identifierValue}.");
    }

    public void AddConsent(string consentType, bool isGranted, string? grantedBy = null, string? notes = null, DateTimeOffset? expirationDate = null)
    {
        var consent = new PatientConsent(Id, consentType, isGranted, grantedBy, notes, expirationDate);
        consents.Add(consent);

        AddTimelineEvent(
            PatientTimelineCategory.ConsentSigned,
            "CONSENT_RECORDED",
            $"Consent '{consentType}' set to {(isGranted ? "GRANTED" : "REVOKED")}.",
            performedBy: grantedBy);
    }

    public void MarkAsMerged(Guid targetPatientId, string mergedBy, string reason)
    {
        TransitionStatus(PatientStatus.Merged, $"Merged into target patient {targetPatientId}. Reason: {reason}", mergedBy);
        MergedIntoPatientId = targetPatientId;

        AddTimelineEvent(
            PatientTimelineCategory.Merged,
            "PATIENT_RECORD_MERGED",
            $"Record merged into primary patient {targetPatientId}. Reason: {reason}",
            performedBy: mergedBy);
    }

    public void AddTimelineEvent(
        PatientTimelineCategory category,
        string eventCode,
        string description,
        string? performedBy = null,
        string? correlationId = null,
        string? workstation = null,
        string? module = "Patient")
    {
        timelineEvents.Add(new PatientTimelineEvent(Id, category, eventCode, description, performedBy, correlationId, workstation, module));
    }
}
