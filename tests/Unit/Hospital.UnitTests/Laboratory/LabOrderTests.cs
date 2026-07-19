using Hospital.Domain.Laboratory;
using Hospital.Domain.Laboratory.Common;
using Xunit;

namespace Hospital.UnitTests.Laboratory;

public class LabOrderTests
{
    [Fact]
    public void CreateLabOrder_InitializesWithRequestedStatusAndPriority()
    {
        // Arrange & Act
        Guid patientId = Guid.NewGuid();
        Guid doctorId = Guid.NewGuid();
        Guid departmentId = Guid.NewGuid();

        var order = new LabOrder(
            labOrderNumber: "LAB-2026-9001",
            patientId: patientId,
            orderingDoctorId: doctorId,
            departmentId: departmentId,
            testCategoryName: "Complete Blood Count",
            priority: LabOrderPriority.Urgent);

        // Assert
        Assert.Equal("LAB-2026-9001", order.LabOrderNumber);
        Assert.Equal(patientId, order.PatientId);
        Assert.Equal(doctorId, order.OrderingDoctorId);
        Assert.Equal(LabOrderStatus.Requested, order.Status);
        Assert.Equal(LabOrderPriority.Urgent, order.Priority);
        Assert.Single(order.TimelineEvents);
    }

    [Fact]
    public void CollectSpecimen_GeneratesAccessionNumberAndBarcodeHash()
    {
        // Arrange
        var order = new LabOrder(
            labOrderNumber: "LAB-2026-9002",
            patientId: Guid.NewGuid(),
            orderingDoctorId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            testCategoryName: "Lipid Profile Panel");

        Guid techId = Guid.NewGuid();

        // Act
        LabSpecimen spec = order.CollectSpecimen(SpecimenType.Blood, "Right arm vein", techId);

        // Assert
        Assert.Equal(LabOrderStatus.SpecimenCollected, order.Status);
        Assert.StartsWith("ACC-", spec.AccessionNumber);
        Assert.NotNull(spec.BarcodeHash);
        Assert.Equal(64, spec.BarcodeHash.Length);
        Assert.Equal(SpecimenStatus.Collected, spec.Status);
    }

    [Fact]
    public void AddParameterValue_EvaluatesNormalAbnormalAndCriticalFlags()
    {
        // Arrange
        var order = new LabOrder(
            labOrderNumber: "LAB-2026-9003",
            patientId: Guid.NewGuid(),
            orderingDoctorId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            testCategoryName: "Serum Potassium Test");

        Guid techId = Guid.NewGuid();
        LabResult res = order.CreateResultRecord("Electrolytes Panel", techId);

        // Act
        res.AddParameterValue("Serum Potassium", 6.8m, "mmol/L", 3.5m, 5.0m, 2.8m, 6.5m);

        // Assert
        Assert.Single(res.Parameters);
        LabTestParameterResult param = res.Parameters.First();
        Assert.Equal(AbnormalFlag.CriticalHigh, param.Flag);
    }

    [Fact]
    public void DualPathologistApproval_TransitionsStatusToApprovedAndPublished()
    {
        // Arrange
        var order = new LabOrder(
            labOrderNumber: "LAB-2026-9004",
            patientId: Guid.NewGuid(),
            orderingDoctorId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            testCategoryName: "Liver Function Test");

        Guid techId = Guid.NewGuid();
        Guid pathologistId = Guid.NewGuid();

        LabResult res = order.CreateResultRecord("LFT Panel", techId);
        res.AddParameterValue("ALT", 25.0m, "U/L", 7.0m, 56.0m, 0.0m, 200.0m);

        // Act
        res.VerifyByTechnician();
        res.ApproveByPathologist(pathologistId);
        res.PublishReport();
        order.CompleteOrder();

        // Assert
        Assert.Equal(LabResultStatus.Published, res.Status);
        Assert.Equal(pathologistId, res.ApprovedByPathologistId);
        Assert.Equal(LabOrderStatus.Completed, order.Status);
        Assert.NotNull(order.CompletedAt);
    }
}
