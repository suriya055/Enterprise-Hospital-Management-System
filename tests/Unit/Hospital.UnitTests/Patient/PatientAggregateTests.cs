using Hospital.Domain.Patient;
using Hospital.Domain.Patient.Common;
using Xunit;

namespace Hospital.UnitTests.Patient;

public class PatientAggregateTests
{
    [Fact]
    public void CreatePatient_InitializesWithRegisteredStatusMRNAndTimelineEvents()
    {
        // Arrange & Act
        var p = new Domain.Patient.Patient(
            mrn: "MRN-2026-000100",
            firstName: "Bruce",
            lastName: "Wayne",
            middleName: "Thomas",
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-38),
            nationalId: "NAT-12345",
            phone: "+1-555-0099",
            email: "bruce.wayne@patient.org");

        // Assert
        Assert.Equal("MRN-2026-000100", p.Mrn);
        Assert.Equal("Bruce Thomas Wayne", p.FullName);
        Assert.Equal(PatientStatus.Registered, p.Status);
        Assert.Equal(2, p.Identifiers.Count); // MRN & NATIONAL_ID
        Assert.Equal("MRN", p.Identifiers.First().IdentifierType);
        Assert.NotNull(p.ClinicalProfile);
        Assert.Equal(3, p.TimelineEvents.Count); // MRN_ADDED, NATIONAL_ID_ADDED, PATIENT_REGISTERED
        Assert.Equal(PatientTimelineCategory.PatientRegistered, p.TimelineEvents.Last().Category);
    }

    [Fact]
    public void UpdateDemographics_UpdatesPropertiesAndAddsTimelineEvent()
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

        int initialEvents = p.TimelineEvents.Count;

        // Act
        p.UpdateDemographics(
            firstName: "Clark",
            lastName: "Kent",
            middleName: "Joseph",
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-35),
            phone: "+1-555-9999",
            email: "clark.kent@dailyplanet.com",
            streetAddress: "344 Clinton St",
            city: "Metropolis",
            postalCode: "10001",
            isConfidential: true,
            updatedBy: "ADMIN",
            reason: "Address and email change");

        // Assert
        Assert.Equal("Clark Joseph Kent", p.FullName);
        Assert.Equal("+1-555-9999", p.Phone);
        Assert.Equal("clark.kent@dailyplanet.com", p.Email);
        Assert.True(p.IsConfidential);
        Assert.Equal(initialEvents + 1, p.TimelineEvents.Count);
        Assert.Equal(PatientTimelineCategory.PatientUpdated, p.TimelineEvents.Last().Category);
    }

    [Fact]
    public void AddEmergencyContact_And_InsurancePolicy_PopulatesCollections()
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

        // Act
        p.AddEmergencyContact("Hippolyta", "MOTHER", "+1-555-0001", priority: 1, isNextOfKin: true);
        p.AddInsurancePolicy("BlueCross", "POL-999", "GRP-123", 80.0m, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddYears(1));

        // Assert
        Assert.Single(p.EmergencyContacts);
        Assert.Equal("Hippolyta", p.EmergencyContacts.First().Name);
        Assert.True(p.EmergencyContacts.First().IsNextOfKin);

        Assert.Single(p.InsurancePolicies);
        Assert.Equal("BlueCross", p.InsurancePolicies.First().ProviderName);
        Assert.Equal("POL-999", p.InsurancePolicies.First().PolicyNumber);
    }

    [Fact]
    public void TransitionStatus_ValidTransition_UpdatesStatusAndAddsTimelineEvent()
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

        int initialEvents = p.TimelineEvents.Count;

        // Act
        p.TransitionStatus(PatientStatus.Active, "Activated upon check-in", "RECEPTIONSIT");

        // Assert
        Assert.Equal(PatientStatus.Active, p.Status);
        Assert.Equal(initialEvents + 1, p.TimelineEvents.Count);
        Assert.Equal(PatientTimelineCategory.StatusChanged, p.TimelineEvents.Last().Category);
    }

    [Fact]
    public void TransitionStatus_InvalidTransition_ThrowsInvalidOperationException()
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

        p.TransitionStatus(PatientStatus.Deceased);

        // Act & Assert (Deceased status cannot transition to Active)
        Assert.Throws<InvalidOperationException>(() => p.TransitionStatus(PatientStatus.Active));
    }

    [Fact]
    public void AddConsent_CreatesConsentAndVersion()
    {
        // Arrange
        var p = new Domain.Patient.Patient(
            mrn: "MRN-2026-000105",
            firstName: "Hal",
            lastName: "Jordan",
            middleName: null,
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-36),
            phone: "+1-555-0044",
            email: "hal.jordan@patient.org");

        // Act
        p.AddConsent("GENERAL_TREATMENT", isGranted: true, grantedBy: "PATIENT", notes: "Initial consent");

        // Assert
        Assert.Single(p.Consents);
        PatientConsent consent = p.Consents.First();
        Assert.True(consent.IsGranted);
        Assert.Single(consent.Versions);
        Assert.Equal(1, consent.Versions.First().VersionNumber);
    }

    [Fact]
    public void MarkAsMerged_SetsMergedStatusAndTargetId()
    {
        // Arrange
        var p = new Domain.Patient.Patient(
            mrn: "MRN-2026-000106",
            firstName: "Victor",
            lastName: "Stone",
            middleName: null,
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-25),
            phone: "+1-555-0033",
            email: "victor.stone@patient.org");
        Guid targetPatientId = Guid.NewGuid();

        // Act
        p.MarkAsMerged(targetPatientId, "SUPERVISOR", "Duplicate record found during MPI audit");

        // Assert
        Assert.True(p.IsMerged);
        Assert.Equal(PatientStatus.Merged, p.Status);
        Assert.Equal(targetPatientId, p.MergedIntoPatientId);
        Assert.Equal(PatientTimelineCategory.Merged, p.TimelineEvents.Last().Category);
    }
}
