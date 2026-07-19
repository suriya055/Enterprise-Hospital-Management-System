using Hospital.Domain.Billing;
using Hospital.Domain.Billing.Common;
using Xunit;

namespace Hospital.UnitTests.Billing;

public class BillingInvoiceTests
{
    [Fact]
    public void CreateInvoice_InitializesWithDraftStatusAndZeroTotals()
    {
        // Arrange & Act
        Guid patientId = Guid.NewGuid();
        Guid doctorId = Guid.NewGuid();
        Guid departmentId = Guid.NewGuid();

        var invoice = new BillingInvoice(
            invoiceNumber: "INV-2026-9001",
            patientId: patientId,
            doctorProfileId: doctorId,
            departmentId: departmentId);

        // Assert
        Assert.Equal("INV-2026-9001", invoice.InvoiceNumber);
        Assert.Equal(patientId, invoice.PatientId);
        Assert.Equal(doctorId, invoice.DoctorProfileId);
        Assert.Equal(InvoiceStatus.Draft, invoice.Status);
        Assert.Equal(0.0m, invoice.TotalAmount);
        Assert.Single(invoice.TimelineEvents);
    }

    [Fact]
    public void AddLineItem_RecalculatesSubtotalTaxAndTotalAmount()
    {
        // Arrange
        var invoice = new BillingInvoice(
            invoiceNumber: "INV-2026-9002",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid());

        // Act
        invoice.AddLineItem(ChargeCategory.Consultation, "CONSULT", "Doctor Consultation", 1, 200.0m, 5.0m);
        invoice.AddLineItem(ChargeCategory.Laboratory, "LAB-CBC", "CBC Blood Test", 1, 100.0m, 0.0m);

        // Assert
        Assert.Equal(2, invoice.LineItems.Count);
        Assert.Equal(300.0m, invoice.SubTotal);
        Assert.Equal(10.0m, invoice.TaxAmount);
        Assert.Equal(310.0m, invoice.TotalAmount);
    }

    [Fact]
    public void GenerateInvoice_TransitionsStatusToGenerated()
    {
        // Arrange
        var invoice = new BillingInvoice(
            invoiceNumber: "INV-2026-9003",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid());
        invoice.AddLineItem(ChargeCategory.Consultation, "CONSULT", "Doctor Consultation", 1, 150.0m);

        // Act
        invoice.GenerateInvoice();

        // Assert
        Assert.Equal(InvoiceStatus.Generated, invoice.Status);
    }

    [Fact]
    public void SubmitInsuranceClaim_TransitionsToInsuranceClaimSubmitted()
    {
        // Arrange
        var invoice = new BillingInvoice(
            invoiceNumber: "INV-2026-9004",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid());
        invoice.AddLineItem(ChargeCategory.Procedure, "PROC-MINOR", "Minor Surgical Procedure", 1, 500.0m);
        invoice.GenerateInvoice();

        // Act
        InsuranceClaim claim = invoice.SubmitInsuranceClaim("Star Health", "POL-990011", "AUTH-1234");

        // Assert
        Assert.Equal(InvoiceStatus.InsuranceClaimSubmitted, invoice.Status);
        Assert.Single(invoice.Claims);
        Assert.Equal("Star Health", claim.InsuranceProviderName);
        Assert.Equal(500.0m, claim.ClaimAmount);
    }

    [Fact]
    public void RecordPayment_FullPayment_TransitionsToPaidInFullAndSetsZeroBalance()
    {
        // Arrange
        var invoice = new BillingInvoice(
            invoiceNumber: "INV-2026-9005",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid());
        invoice.AddLineItem(ChargeCategory.Pharmacy, "MED-90", "Prescription Medication", 1, 100.0m);
        invoice.GenerateInvoice();

        Guid cashierId = Guid.NewGuid();

        // Act
        PaymentReceipt receipt = invoice.RecordPayment(Guid.NewGuid(), "Credit Card", 100.0m, "TXN-7788", cashierId);

        // Assert
        Assert.Equal(InvoiceStatus.PaidInFull, invoice.Status);
        Assert.Equal(100.0m, invoice.PaidAmount);
        Assert.Equal(0.0m, invoice.OutstandingBalance);
        Assert.NotNull(invoice.PaidAt);
        Assert.Single(invoice.Receipts);
        Assert.Equal("Credit Card", receipt.PaymentMethodName);
    }

    [Fact]
    public void RecordPayment_PartialPayment_TransitionsToPartiallyPaid()
    {
        // Arrange
        var invoice = new BillingInvoice(
            invoiceNumber: "INV-2026-9006",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid());
        invoice.AddLineItem(ChargeCategory.Consultation, "CONSULT", "Consultation", 1, 200.0m);
        invoice.GenerateInvoice();

        // Act
        invoice.RecordPayment(Guid.NewGuid(), "Cash", 50.0m, "TXN-CASH-1", Guid.NewGuid());

        // Assert
        Assert.Equal(InvoiceStatus.PartiallyPaid, invoice.Status);
        Assert.Equal(50.0m, invoice.PaidAmount);
        Assert.Equal(150.0m, invoice.OutstandingBalance);
    }
}
