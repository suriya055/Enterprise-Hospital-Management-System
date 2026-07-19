using Hospital.Domain.Billing;
using Hospital.Domain.Billing.Common;

namespace Hospital.Infrastructure.Billing.Seed;

public static class SeedBillingProvider
{
    public static List<BillingInvoice> GetSeedBillingInvoices(
        Guid defaultPatientId,
        Guid defaultDoctorId,
        Guid defaultDepartmentId)
    {
        var invoice1 = new BillingInvoice(
            invoiceNumber: "INV-2026-000101",
            patientId: defaultPatientId,
            doctorProfileId: defaultDoctorId,
            departmentId: defaultDepartmentId,
            encounterId: null,
            discountAmount: 10.0m);

        invoice1.AddLineItem(ChargeCategory.Consultation, "CONSULT-GEN", "General Outpatient Consultation", 1, 150.0m, 5.0m);
        invoice1.AddLineItem(ChargeCategory.Laboratory, "LAB-CBC", "Complete Blood Count (CBC) with Differential", 1, 85.0m, 0.0m);
        invoice1.AddLineItem(ChargeCategory.Pharmacy, "DRUG-AML5", "Amlodipine Besylate 5mg (90 Days Supply)", 1, 45.0m, 0.0m);

        invoice1.GenerateInvoice();
        invoice1.SubmitInsuranceClaim("Star Health & Allied Insurance", "POL-88997766", "PA-991100");
        invoice1.RecordPayment(Guid.NewGuid(), "Credit Card (Visa)", 277.5m, "TXN-99881122", defaultDoctorId);

        return [invoice1];
    }
}
