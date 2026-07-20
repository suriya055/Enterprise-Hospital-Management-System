using Hospital.Domain.Doctor;
using Hospital.Domain.Doctor.Common;

namespace Hospital.Infrastructure.Doctor.Seed;

public static class SeedDoctorProvider
{
    public static List<DoctorProfile> GetSeedDoctors(Guid defaultEmployeeId, Guid defaultSpecialtyId)
    {
        var doc1 = new DoctorProfile(
            employeeId: defaultEmployeeId,
            doctorCode: "DOC-2026-0001",
            medicalCouncilRegistrationNumber: "MCRN-998822",
            licensingBoard: "State Medical Council",
            primarySpecialtyId: defaultSpecialtyId,
            opdFee: 150.00m);

        doc1.TransitionCredentialStatus(DoctorCredentialStatus.UnderReview, "Credentialing application submitted for review", "SYSTEM");
        doc1.TransitionCredentialStatus(DoctorCredentialStatus.Approved, "Credentialing committee approved", "SYSTEM");
        doc1.GrantPrivilege("OPD_CONSULTATION", "CREDENTIALING_COMMITTEE", "Granted OPD privilege");
        doc1.GrantPrivilege("INPATIENT_ADMISSION", "CREDENTIALING_COMMITTEE", "Granted IPD privilege");
        doc1.AddCertification("BOARD_CERTIFICATION", "BOARD-CARD-9911", "American Board of Internal Medicine", DateTimeOffset.UtcNow.AddYears(3));

        return [doc1];
    }
}
