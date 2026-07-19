using Hospital.Domain.Pharmacy;
using Hospital.Domain.Pharmacy.Common;

namespace Hospital.Infrastructure.Pharmacy.Seed;

public static class SeedPharmacyProvider
{
    public static List<PharmacyOrder> GetSeedPharmacyOrders(
        Guid defaultPatientId,
        Guid defaultDoctorId,
        Guid defaultDepartmentId)
    {
        var order1 = new PharmacyOrder(
            pharmacyOrderNumber: "PHARM-2026-000101",
            patientId: defaultPatientId,
            doctorProfileId: defaultDoctorId,
            departmentId: defaultDepartmentId,
            medicationName: "Amlodipine Besylate",
            dosage: "5mg",
            frequency: "Once daily in morning",
            durationDays: 90,
            prescriptionId: null,
            priority: PharmacyOrderPriority.Routine,
            specialInstructions: "Take after breakfast with water");

        order1.VerifyByPharmacist(defaultDoctorId, "Verified: No drug interactions or allergy conflicts.");
        order1.RecordDispensing(
            substitutedDrugName: "Amlodipine 5mg (Generic)",
            batchNumber: "BATCH-2026-AML90",
            lotNumber: "LOT-998811",
            expiryDate: DateTimeOffset.UtcNow.AddYears(2),
            quantityDispensed: 90,
            pharmacistId: defaultDoctorId);
        order1.RecordPatientHandover("Self Patient", "Counseled on once-daily morning dose and potential mild ankle edema.", defaultDoctorId);

        return [order1];
    }
}
