using Hospital.Domain.Laboratory;
using Hospital.Domain.Laboratory.Common;

namespace Hospital.Infrastructure.Laboratory.Seed;

public static class SeedLaboratoryProvider
{
    public static List<LabOrder> GetSeedLabOrders(
        Guid defaultPatientId,
        Guid defaultDoctorId,
        Guid defaultDepartmentId)
    {
        var order1 = new LabOrder(
            labOrderNumber: "LAB-2026-000101",
            patientId: defaultPatientId,
            orderingDoctorId: defaultDoctorId,
            departmentId: defaultDepartmentId,
            testCategoryName: "Complete Blood Count & Lipid Panel",
            medicalOrderId: null,
            priority: LabOrderPriority.Routine,
            clinicalNotes: "Fasting lipid profile and routine CBC evaluation");

        LabSpecimen spec = order1.CollectSpecimen(SpecimenType.Blood, "Left Antecubital Fossa", defaultDoctorId);
        spec.MarkReceivedInLab();

        LabResult res = order1.CreateResultRecord("Lipid Profile Panel", defaultDoctorId);
        res.AddParameterValue("Serum Cholesterol", 195.0m, "mg/dL", 120.0m, 200.0m, 50.0m, 350.0m);
        res.AddParameterValue("Triglycerides", 140.0m, "mg/dL", 40.0m, 150.0m, 20.0m, 500.0m);
        res.AddParameterValue("HDL Cholesterol", 55.0m, "mg/dL", 40.0m, 90.0m, 10.0m, 150.0m);
        res.AddParameterValue("LDL Cholesterol", 112.0m, "mg/dL", 50.0m, 130.0m, 20.0m, 250.0m);

        res.VerifyByTechnician();
        res.ApproveByPathologist(defaultDoctorId);
        res.PublishReport();

        order1.CompleteOrder();

        return [order1];
    }
}
