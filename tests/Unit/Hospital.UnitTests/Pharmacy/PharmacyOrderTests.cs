using Hospital.Domain.Pharmacy;
using Hospital.Domain.Pharmacy.Common;
using Xunit;

namespace Hospital.UnitTests.Pharmacy;

public class PharmacyOrderTests
{
    [Fact]
    public void CreatePharmacyOrder_InitializesWithReceivedStatusAndPriority()
    {
        // Arrange & Act
        Guid patientId = Guid.NewGuid();
        Guid doctorId = Guid.NewGuid();
        Guid departmentId = Guid.NewGuid();

        var order = new PharmacyOrder(
            pharmacyOrderNumber: "PHARM-2026-9001",
            patientId: patientId,
            doctorProfileId: doctorId,
            departmentId: departmentId,
            medicationName: "Metformin Hydrochloride",
            dosage: "500mg",
            frequency: "Twice daily after meals",
            durationDays: 30,
            priority: PharmacyOrderPriority.Routine);

        // Assert
        Assert.Equal("PHARM-2026-9001", order.PharmacyOrderNumber);
        Assert.Equal(patientId, order.PatientId);
        Assert.Equal(doctorId, order.DoctorProfileId);
        Assert.Equal("Metformin Hydrochloride", order.MedicationName);
        Assert.Equal(PharmacyOrderStatus.Received, order.Status);
        Assert.Single(order.TimelineEvents);
    }

    [Fact]
    public void PharmacistVerify_ClinicalCheck_TransitionsToPharmacistVerified()
    {
        // Arrange
        var order = new PharmacyOrder(
            pharmacyOrderNumber: "PHARM-2026-9002",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            medicationName: "Atorvastatin Calcium",
            dosage: "20mg",
            frequency: "Once daily at bedtime",
            durationDays: 30);

        Guid pharmacistId = Guid.NewGuid();

        // Act
        order.VerifyByPharmacist(pharmacistId, "Clinical check clear. Dose and renal clearance normal.");

        // Assert
        Assert.Equal(PharmacyOrderStatus.PharmacistVerified, order.Status);
        Assert.NotNull(order.Verification);
        Assert.Equal(pharmacistId, order.Verification.PharmacistId);
        Assert.Equal(VerificationStatus.Verified, order.Verification.Status);
    }

    [Fact]
    public void RecordDispensing_BatchAllocationAndSubstitution_TransitionsToDispensed()
    {
        // Arrange
        var order = new PharmacyOrder(
            pharmacyOrderNumber: "PHARM-2026-9003",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            medicationName: "Amoxicillin",
            dosage: "500mg",
            frequency: "Three times daily",
            durationDays: 10);

        Guid pharmacistId = Guid.NewGuid();
        order.VerifyByPharmacist(pharmacistId);

        // Act
        DispensingRecord record = order.RecordDispensing(
            substitutedDrugName: "Amoxicillin Trihydrate 500mg",
            batchNumber: "BATCH-2026-AMX500",
            lotNumber: "LOT-112233",
            expiryDate: DateTimeOffset.UtcNow.AddYears(1),
            quantityDispensed: 30,
            pharmacistId: pharmacistId);

        // Assert
        Assert.Equal(PharmacyOrderStatus.Dispensed, order.Status);
        Assert.Single(order.DispensingRecords);
        Assert.Equal("Amoxicillin Trihydrate 500mg", record.DispensedMedicationName);
        Assert.Equal("BATCH-2026-AMX500", record.BatchNumber);
        Assert.Equal(30, record.QuantityDispensed);
    }

    [Fact]
    public void RecordPatientHandover_Counseling_TransitionsToHandedToPatientAndCompletesOrder()
    {
        // Arrange
        var order = new PharmacyOrder(
            pharmacyOrderNumber: "PHARM-2026-9004",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            medicationName: "Omeprazole",
            dosage: "20mg",
            frequency: "Once daily before breakfast",
            durationDays: 14);

        Guid pharmacistId = Guid.NewGuid();
        order.VerifyByPharmacist(pharmacistId);
        order.RecordDispensing("Omeprazole 20mg", "B-9988", "L-77", DateTimeOffset.UtcNow.AddYears(1), 14, pharmacistId);

        // Act
        order.RecordPatientHandover("Jane Doe (Mother)", "Counseled on swallow whole, take 30 min before food.", pharmacistId);

        // Assert
        Assert.Equal(PharmacyOrderStatus.HandedToPatient, order.Status);
        Assert.NotNull(order.Handover);
        Assert.Equal("Jane Doe (Mother)", order.Handover.RecipientName);
        Assert.NotNull(order.CompletedAt);
    }
}
