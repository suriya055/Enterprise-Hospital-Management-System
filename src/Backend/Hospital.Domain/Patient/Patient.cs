using Hospital.Domain.MasterData.Common;
using Hospital.Domain.Patient.Common;
using Hospital.Domain.Patient.ValueObjects;

namespace Hospital.Domain.Patient;

public sealed class Patient : MasterEntity
{
    private readonly List<PatientIdentifier> identifiers = [];
    private readonly List<PatientRegistrationHistory> registrationHistories = [];
    private readonly List<PatientRelationship> relationships = [];
    private readonly List<PatientConsent> consents = [];
    private readonly List<PatientTimelineEvent> timelineEvents = [];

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
        string? phone,
        string? email,
        Guid? primaryDoctorId = null,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), mrn, $"{firstName} {lastName}".Trim(), "Patient Master Record", 0, tenantId)
    {
        Mrn = string.IsNullOrWhiteSpace(mrn) ? throw new ArgumentException("MRN cannot be empty.", nameof(mrn)) : mrn.Trim().ToUpperInvariant();
        FirstName = string.IsNullOrWhiteSpace(firstName) ? throw new ArgumentException("First name cannot be empty.", nameof(firstName)) : firstName.Trim();
        LastName = string.IsNullOrWhiteSpace(lastName) ? throw new ArgumentException("Last name cannot be empty.", nameof(lastName)) : lastName.Trim();
        MiddleName = middleName?.Trim();
        Gender = string.IsNullOrWhiteSpace(gender) ? "UNSPECIFIED" : gender.Trim().ToUpperInvariant();
        DateOfBirth = dateOfBirth;
        Phone = phone?.Trim();
        Email = email?.Trim();
        PrimaryDoctorId = primaryDoctorId;
        Status = PatientStatus.Draft;

        AddIdentifier("MRN", Mrn, "SYSTEM", isPrimary: true);
        AddTimelineEvent("PATIENT_CREATED", $"Patient record for {FirstName} {LastName} created with MRN {Mrn}.");
    }

    public string Mrn { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string? MiddleName { get; private set; }

    public string FullName => string.IsNullOrWhiteSpace(MiddleName) ? $"{FirstName} {LastName}" : $"{FirstName} {MiddleName} {LastName}";

    public string Gender { get; private set; }

    public DateTimeOffset DateOfBirth { get; private set; }

    public string? Phone { get; private set; }

    public string? Email { get; private set; }

    public string? BloodGroup { get; private set; }

    public Guid? PrimaryDoctorId { get; private set; }

    public PatientStatus Status { get; private set; }

    public bool IsConfidential { get; private set; }

    public bool IsMerged => Status == PatientStatus.Merged;

    public Guid? MergedIntoPatientId { get; private set; }

    public IReadOnlyCollection<PatientIdentifier> Identifiers => identifiers.AsReadOnly();

    public IReadOnlyCollection<PatientRegistrationHistory> RegistrationHistories => registrationHistories.AsReadOnly();

    public IReadOnlyCollection<PatientRelationship> Relationships => relationships.AsReadOnly();

    public IReadOnlyCollection<PatientConsent> Consents => consents.AsReadOnly();

    public IReadOnlyCollection<PatientTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void TransitionStatus(PatientStatus newStatus, string? reason = null, string? updatedBy = null)
    {
        PatientStatusStateMachine.ValidateTransition(Status, newStatus);
        PatientStatus oldStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent("STATUS_CHANGED", $"Status changed from {oldStatus} to {newStatus}. Reason: {reason ?? "N/A"}", updatedBy);
    }

    public void AddIdentifier(string identifierType, string identifierValue, string issuingAuthority, bool isPrimary = false)
    {
        var id = new PatientIdentifier(Id, identifierType, identifierValue, issuingAuthority, isPrimary);
        identifiers.Add(id);

        AddTimelineEvent("IDENTIFIER_ADDED", $"Added {identifierType} Identifier: {identifierValue}.");
    }

    public void AddRegistrationHistory(Guid facilityId, Guid? registrarEmployeeId, string? encounterType)
    {
        var reg = new PatientRegistrationHistory(Id, facilityId, registrarEmployeeId, encounterType);
        registrationHistories.Add(reg);

        AddTimelineEvent("REGISTRATION_RECORDED", $"Recorded registration encounter at facility {facilityId}.");
    }

    public void AddRelationship(string relationshipType, string relatedPersonName, string? contactPhone)
    {
        var rel = new PatientRelationship(Id, relationshipType, relatedPersonName, contactPhone);
        relationships.Add(rel);

        AddTimelineEvent("RELATIONSHIP_ADDED", $"Added {relationshipType} contact: {relatedPersonName}.");
    }

    public void AddConsent(string consentType, bool isGranted, string? grantedBy = null, string? notes = null)
    {
        var consent = new PatientConsent(Id, consentType, isGranted, grantedBy, notes);
        consents.Add(consent);

        AddTimelineEvent("CONSENT_UPDATED", $"Updated consent '{consentType}' -> {(isGranted ? "GRANTED" : "REVOKED")}.", grantedBy);
    }

    public void MarkAsMerged(Guid targetPatientId, string? mergedBy = null)
    {
        TransitionStatus(PatientStatus.Merged, $"Merged into target patient {targetPatientId}", mergedBy);
        MergedIntoPatientId = targetPatientId;
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new PatientTimelineEvent(Id, eventCode, description, performedBy));
    }
}
