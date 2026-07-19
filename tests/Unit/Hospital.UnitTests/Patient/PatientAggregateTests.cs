using Hospital.Domain.Patient;
using Hospital.Domain.Patient.Common;
using Xunit;

namespace Hospital.UnitTests.Patient;

public class PatientAggregateTests
{
    [Fact]
    public void CreatePatient_InitializesWithDraftStatusMRNAndTimelineEvents()
    {
        // Arrange & Act
        var p = new Domain.Patient.Patient(
            mrn: "MRN-2026-000100",
            firstName: "Bruce",
            lastName: "Wayne",
            middleName: "Thomas",
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-38),
            phone: "+1-555-0099",
            email: "bruce.wayne@patient.org");

        // Assert
        Assert.Equal("MRN-2026-000100", p.Mrn);
        Assert.Equal("Bruce Thomas Wayne", p.FullName);
        Assert.Equal(PatientStatus.Draft, p.Status);
        Assert.Single(p.Identifiers);
        Assert.Equal("MRN", p.Identifiers.First().IdentifierType);
        Assert.Equal(2, p.TimelineEvents.Count);
    }

    [Fact]
    public void TransitionStatus_ValidTransition_UpdatesStatusAndAddsTimelineEvent()
    {
        // Arrange
        var p = new Domain.Patient.Patient(
            mrn: "MRN-2026-000101",
            firstName: "Clark",
            lastName: "Kent",
            middleName: null,
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-35),
            phone: "+1-555-0088",
            email: "clark.kent@patient.org");

        // Act
        p.TransitionStatus(PatientStatus.Registered, "Completed desk registration", "REGISTRAR");

        // Assert
        Assert.Equal(PatientStatus.Registered, p.Status);
        Assert.Equal(3, p.TimelineEvents.Count);
        Assert.Equal("STATUS_CHANGED", p.TimelineEvents.Last().EventCode);
    }

    [Fact]
    public void TransitionStatus_InvalidTransition_ThrowsInvalidOperationException()
    {
        // Arrange
        var p = new Domain.Patient.Patient(
            mrn: "MRN-2026-000102",
            firstName: "Diana",
            lastName: "Prince",
            middleName: null,
            gender: "FEMALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-30),
            phone: "+1-555-0077",
            email: "diana.prince@patient.org");

        // Act & Assert (Deceased status cannot transition to Active)
        p.TransitionStatus(PatientStatus.Registered);
        p.TransitionStatus(PatientStatus.Deceased);
        Assert.Throws<InvalidOperationException>(() => p.TransitionStatus(PatientStatus.Active));
    }

    [Fact]
    public void AddConsent_CreatesConsentAndVersion()
    {
        // Arrange
        var p = new Domain.Patient.Patient(
            mrn: "MRN-2026-000103",
            firstName: "Barry",
            lastName: "Allen",
            middleName: null,
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-28),
            phone: "+1-555-0066",
            email: "barry.allen@patient.org");

        // Act
        p.AddConsent("GENERAL_TREATMENT", isGranted: true, grantedBy: "PATIENT", notes: "Initial consent");

        // Assert
        Assert.Single(p.Consents);
        PatientConsent consent = p.Consents.First();
        Assert.True(consent.IsGranted);
        Assert.Single(consent.Versions);
    }

    [Fact]
    public void MarkAsMerged_SetsMergedStatusAndTargetId()
    {
        // Arrange
        var p = new Domain.Patient.Patient(
            mrn: "MRN-2026-000104",
            firstName: "Arthur",
            lastName: "Curry",
            middleName: null,
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-34),
            phone: "+1-555-0055",
            email: "arthur.curry@patient.org");
        Guid targetPatientId = Guid.NewGuid();

        // Act
        p.TransitionStatus(PatientStatus.Registered);
        p.MarkAsMerged(targetPatientId, "SUPERVISOR");

        // Assert
        Assert.True(p.IsMerged);
        Assert.Equal(PatientStatus.Merged, p.Status);
        Assert.Equal(targetPatientId, p.MergedIntoPatientId);
    }
}
