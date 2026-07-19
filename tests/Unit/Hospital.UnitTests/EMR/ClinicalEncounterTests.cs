using Hospital.Domain.EMR;
using Hospital.Domain.EMR.Common;
using Xunit;

namespace Hospital.UnitTests.EMR;

public class ClinicalEncounterTests
{
    [Fact]
    public void StartEncounter_InitializesWithInProgressStatusAndChiefComplaint()
    {
        // Arrange & Act
        Guid patientId = Guid.NewGuid();
        Guid doctorId = Guid.NewGuid();
        Guid departmentId = Guid.NewGuid();

        var enc = new ClinicalEncounter(
            encounterNumber: "ENC-2026-9001",
            patientId: patientId,
            doctorProfileId: doctorId,
            departmentId: departmentId,
            appointmentId: null,
            type: EncounterType.Outpatient,
            chiefComplaint: "Acute Fever and Cough");

        // Assert
        Assert.Equal("ENC-2026-9001", enc.EncounterNumber);
        Assert.Equal(patientId, enc.PatientId);
        Assert.Equal(doctorId, enc.DoctorProfileId);
        Assert.Equal(EncounterStatus.InProgress, enc.Status);
        Assert.Equal(EncounterType.Outpatient, enc.Type);
        Assert.Equal("Acute Fever and Cough", enc.ChiefComplaint);
        Assert.Single(enc.TimelineEvents);
    }

    [Fact]
    public void UpdateSoapNotes_SetsSOAPSectionsAndAddsTimelineEvent()
    {
        // Arrange
        var enc = new ClinicalEncounter(
            encounterNumber: "ENC-2026-9002",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid());

        // Act
        enc.UpdateSoapNotes(
            subjective: "Patient complains of chest tightness",
            objective: "BP 130/85, HR 80 bpm, Lungs clear",
            assessment: "Chest pain, unspecified",
            plan: "ECG, Troponin I test, follow up in 24 hours");

        // Assert
        Assert.Equal("Patient complains of chest tightness", enc.SubjectiveNotes);
        Assert.Equal("BP 130/85, HR 80 bpm, Lungs clear", enc.ObjectiveNotes);
        Assert.Equal("Chest pain, unspecified", enc.AssessmentNotes);
        Assert.Equal("ECG, Troponin I test, follow up in 24 hours", enc.PlanNotes);
        Assert.Equal(2, enc.TimelineEvents.Count);
    }

    [Fact]
    public void SignEncounter_GeneratesDigitalSignatureAndLocksEncounter()
    {
        // Arrange
        var enc = new ClinicalEncounter(
            encounterNumber: "ENC-2026-9003",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid());

        enc.UpdateSoapNotes("S", "O", "A", "P");
        Guid doctorId = Guid.NewGuid();

        // Act
        enc.SignEncounter(doctorId);

        // Assert
        Assert.Equal(EncounterStatus.Signed, enc.Status);
        Assert.NotNull(enc.SignedAt);
        Assert.Equal(doctorId, enc.SignedByDoctorId);
        Assert.NotNull(enc.DigitalSignatureHash);
        Assert.Equal(64, enc.DigitalSignatureHash.Length);

        // Assert that modifying SOAP notes after signature throws InvalidOperationException
        Assert.Throws<InvalidOperationException>(() => enc.UpdateSoapNotes("S2", "O2", "A2", "P2"));
    }

    [Fact]
    public void AddAmendment_PostSignature_TransitionsToAmendedAndPreservesAuditTrail()
    {
        // Arrange
        var enc = new ClinicalEncounter(
            encounterNumber: "ENC-2026-9004",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid());

        Guid doctorId = Guid.NewGuid();
        enc.SignEncounter(doctorId);

        // Act
        enc.AddAmendment("Typo correction in dosage", "Amended plan to clarify 5mg vs 10mg", "DR_SMITH");

        // Assert
        Assert.Equal(EncounterStatus.Amended, enc.Status);
        Assert.Single(enc.Amendments);
        EncounterAmendment amend = enc.Amendments.First();
        Assert.Equal("Typo correction in dosage", amend.AmendmentReason);
        Assert.Equal("DR_SMITH", amend.AmendedBy);
    }
}
