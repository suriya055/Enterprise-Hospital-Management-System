using Hospital.Domain.EMR;
using Hospital.Domain.EMR.Common;

namespace Hospital.Infrastructure.EMR.Seed;

public static class SeedEMRProvider
{
    public static List<ClinicalEncounter> GetSeedEncounters(
        Guid defaultPatientId,
        Guid defaultDoctorId,
        Guid defaultDepartmentId)
    {
        var enc1 = new ClinicalEncounter(
            encounterNumber: "ENC-2026-000101",
            patientId: defaultPatientId,
            doctorProfileId: defaultDoctorId,
            departmentId: defaultDepartmentId,
            appointmentId: null,
            type: EncounterType.Outpatient,
            chiefComplaint: "Routine Follow-up & Hypertension Evaluation");

        enc1.RecordVitals(temp: 36.8m, sys: 124, dia: 82, hr: 74, rr: 16, spo2: 99.0m);
        enc1.UpdateSoapNotes(
            subjective: "Patient reports feeling well. No headache, chest pain, or dyspnea.",
            objective: "BP 124/82 mmHg, HR 74 bpm, S1 S2 dual normal, chest clear.",
            assessment: "Essential Essential Hypertension, well controlled.",
            plan: "Continue Amlodipine 5mg daily. Recheck BP in 3 months.");
        enc1.AddDiagnosis(Guid.NewGuid(), "I10", "Essential (primary) hypertension", isPrimary: true, type: DiagnosisType.Final);
        enc1.IssuePrescription("Amlodipine Besylate", "5mg", "Once daily in morning", 90, "Take with water");
        enc1.RequestMedicalOrder("LABORATORY", "Lipid Profile Panel", "Fasting 12 hours required");

        return [enc1];
    }
}
