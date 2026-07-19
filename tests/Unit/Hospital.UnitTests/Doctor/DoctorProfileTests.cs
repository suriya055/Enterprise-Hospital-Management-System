using Hospital.Domain.Doctor;
using Hospital.Domain.Doctor.Common;
using Xunit;

namespace Hospital.UnitTests.Doctor;

public class DoctorProfileTests
{
    [Fact]
    public void CreateDoctorProfile_InitializesWithPendingStatusAndSpecialty()
    {
        // Arrange & Act
        Guid employeeId = Guid.NewGuid();
        Guid specialtyId = Guid.NewGuid();
        var doc = new DoctorProfile(
            employeeId: employeeId,
            doctorCode: "DOC-2026-9001",
            medicalCouncilRegistrationNumber: "MCRN-554433",
            licensingBoard: "State Medical Council",
            primarySpecialtyId: specialtyId,
            opdFee: 200.00m);

        // Assert
        Assert.Equal(employeeId, doc.EmployeeId);
        Assert.Equal("DOC-2026-9001", doc.DoctorCode);
        Assert.Equal("MCRN-554433", doc.MedicalCouncilRegistrationNumber);
        Assert.Equal(DoctorCredentialStatus.Pending, doc.CredentialStatus);
        Assert.Equal(200.00m, doc.OpdConsultationFee);
        Assert.Single(doc.Specialties);
        Assert.True(doc.Specialties.First().IsPrimary);
        Assert.Equal(2, doc.TimelineEvents.Count);
    }

    [Fact]
    public void TransitionCredentialStatus_ValidTransition_UpdatesStatusAndAddsTimelineEvent()
    {
        // Arrange
        var doc = new DoctorProfile(
            employeeId: Guid.NewGuid(),
            doctorCode: "DOC-2026-9002",
            medicalCouncilRegistrationNumber: "MCRN-554434",
            licensingBoard: "State Medical Council",
            primarySpecialtyId: Guid.NewGuid());

        // Act
        doc.TransitionCredentialStatus(DoctorCredentialStatus.UnderReview, "Review initiated");
        doc.TransitionCredentialStatus(DoctorCredentialStatus.Approved, "Board verified");

        // Assert
        Assert.Equal(DoctorCredentialStatus.Approved, doc.CredentialStatus);
        Assert.Equal(4, doc.TimelineEvents.Count);
        Assert.Equal("CREDENTIAL_STATUS_CHANGED", doc.TimelineEvents.Last().EventCode);
    }

    [Fact]
    public void GrantPrivilege_CreatesPrivilegeWithVersion()
    {
        // Arrange
        var doc = new DoctorProfile(
            employeeId: Guid.NewGuid(),
            doctorCode: "DOC-2026-9003",
            medicalCouncilRegistrationNumber: "MCRN-554435",
            licensingBoard: "State Medical Council",
            primarySpecialtyId: Guid.NewGuid());

        // Act
        doc.GrantPrivilege("SURGICAL_PROCEDURES", "CREDENTIALING_COMMITTEE", "Granted surgical privileges");

        // Assert
        Assert.Single(doc.Privileges);
        DoctorPrivilege priv = doc.Privileges.First();
        Assert.Equal("SURGICAL_PROCEDURES", priv.PrivilegeCode);
        Assert.True(priv.IsActive);
        Assert.Single(priv.Versions);
    }

    [Fact]
    public void UpdateFees_UpdatesConsultationFeesAndTimelineEvent()
    {
        // Arrange
        var doc = new DoctorProfile(
            employeeId: Guid.NewGuid(),
            doctorCode: "DOC-2026-9004",
            medicalCouncilRegistrationNumber: "MCRN-554436",
            licensingBoard: "State Medical Council",
            primarySpecialtyId: Guid.NewGuid());

        // Act
        doc.UpdateFees(250.00m, 125.00m, "ADMINISTRATOR");

        // Assert
        Assert.Equal(250.00m, doc.OpdConsultationFee);
        Assert.Equal(125.00m, doc.FollowUpConsultationFee);
        Assert.Equal("FEE_SCHEDULE_UPDATED", doc.TimelineEvents.Last().EventCode);
    }
}
