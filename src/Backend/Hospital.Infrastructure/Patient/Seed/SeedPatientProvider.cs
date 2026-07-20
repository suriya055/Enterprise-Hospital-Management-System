using Hospital.Domain.Patient;
using Hospital.Domain.Patient.Common;

namespace Hospital.Infrastructure.Patient.Seed;

public static class SeedPatientProvider
{
    public static List<Domain.Patient.Patient> GetSeedPatients()
    {
        var p1 = new Domain.Patient.Patient(
            mrn: "MRN-2026-000001",
            firstName: "Charles",
            lastName: "Xavier",
            middleName: "Francis",
            gender: "MALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-45),
            phone: "+1-555-8801",
            email: "charles.xavier@patient.org");

        p1.TransitionStatus(PatientStatus.Registered, "Completed initial intake registration", "SYSTEM");
        p1.TransitionStatus(PatientStatus.Active, "Initial registration active", "SYSTEM");
        p1.AddIdentifier("NATIONAL_ID", "SSN-998-00-1122", "SSN Authority", isPrimary: false);
        p1.AddConsent("GENERAL_TREATMENT", isGranted: true, grantedBy: "PATIENT", notes: "Signed general consent form");

        var p2 = new Domain.Patient.Patient(
            mrn: "MRN-2026-000002",
            firstName: "Jean",
            lastName: "Grey",
            middleName: "Elaine",
            gender: "FEMALE",
            dateOfBirth: DateTimeOffset.UtcNow.AddYears(-32),
            phone: "+1-555-8802",
            email: "jean.grey@patient.org");

        p2.TransitionStatus(PatientStatus.Registered, "Completed initial intake registration", "SYSTEM");
        p2.TransitionStatus(PatientStatus.Active, "Initial registration active", "SYSTEM");
        p2.AddConsent("DATA_SHARING", isGranted: true, grantedBy: "PATIENT", notes: "Consented to health telemetry research");

        return [p1, p2];
    }
}
