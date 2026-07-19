using Hospital.Domain.Billing.Common;
using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.Billing;

public sealed class BillingInvoice : MasterEntity
{
    private readonly List<InvoiceLineItem> lineItems = [];
    private readonly List<InsuranceClaim> claims = [];
    private readonly List<PaymentReceipt> receipts = [];
    private readonly List<BillingTimelineEvent> timelineEvents = [];

    private BillingInvoice()
    {
        InvoiceNumber = string.Empty;
        Status = InvoiceStatus.Draft;
    }

    public BillingInvoice(
        string invoiceNumber,
        Guid patientId,
        Guid doctorProfileId,
        Guid departmentId,
        Guid? encounterId = null,
        decimal discountAmount = 0.0m,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), invoiceNumber, $"Billing Invoice {invoiceNumber}", "Consolidated Financial Billing Aggregate", 0, tenantId)
    {
        InvoiceNumber = string.IsNullOrWhiteSpace(invoiceNumber) ? throw new ArgumentException("Invoice number cannot be empty.", nameof(invoiceNumber)) : invoiceNumber.Trim().ToUpperInvariant();
        PatientId = patientId;
        DoctorProfileId = doctorProfileId;
        DepartmentId = departmentId;
        EncounterId = encounterId;
        DiscountAmount = discountAmount;
        Status = InvoiceStatus.Draft;
        InvoiceDate = DateTimeOffset.UtcNow;

        AddTimelineEvent("INVOICE_CREATED", $"Draft invoice created for Patient {patientId}.");
    }

    public string InvoiceNumber { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public Guid? EncounterId { get; private set; }

    public InvoiceStatus Status { get; private set; }

    public decimal SubTotal { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal DiscountAmount { get; private set; }

    public decimal TotalAmount { get; private set; }

    public decimal PatientCopayAmount { get; private set; }

    public decimal InsuranceCoveredAmount { get; private set; }

    public decimal PaidAmount { get; private set; }

    public decimal OutstandingBalance => TotalAmount - PaidAmount;

    public DateTimeOffset InvoiceDate { get; private set; }

    public DateTimeOffset? PaidAt { get; private set; }

    public IReadOnlyCollection<InvoiceLineItem> LineItems => lineItems.AsReadOnly();

    public IReadOnlyCollection<InsuranceClaim> Claims => claims.AsReadOnly();

    public IReadOnlyCollection<PaymentReceipt> Receipts => receipts.AsReadOnly();

    public IReadOnlyCollection<BillingTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void AddLineItem(ChargeCategory category, string itemCode, string itemDescription, int quantity, decimal unitPrice, decimal taxRate = 0.0m)
    {
        if (Status != InvoiceStatus.Draft)
        {
            throw new InvalidOperationException("Line items can only be added while invoice is in Draft status.");
        }

        var item = new InvoiceLineItem(Id, category, itemCode, itemDescription, quantity, unitPrice, taxRate);
        lineItems.Add(item);

        RecalculateTotals();
        AddTimelineEvent("LINE_ITEM_ADDED", $"Added {category} line item: {itemDescription} (Qty: {quantity}, Amount: ${item.TotalAmount}).");
    }

    public void GenerateInvoice()
    {
        InvoiceStatusStateMachine.ValidateTransition(Status, InvoiceStatus.Generated);
        Status = InvoiceStatus.Generated;
        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("INVOICE_GENERATED", $"Generated official invoice {InvoiceNumber} with total amount ${TotalAmount}.");
    }

    public InsuranceClaim SubmitInsuranceClaim(string providerName, string policyNumber, string? preAuthCode = null)
    {
        InvoiceStatusStateMachine.ValidateTransition(Status, InvoiceStatus.InsuranceClaimSubmitted);

        decimal claimAmount = TotalAmount;
        var claim = new InsuranceClaim(Id, PatientId, providerName, policyNumber, claimAmount, preAuthCode);
        claims.Add(claim);

        Status = InvoiceStatus.InsuranceClaimSubmitted;
        InsuranceCoveredAmount = claimAmount;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddTimelineEvent("INSURANCE_CLAIM_SUBMITTED", $"Submitted insurance claim {claim.ClaimNumber} to {providerName} for ${claimAmount}.");
        return claim;
    }

    public PaymentReceipt RecordPayment(Guid paymentMethodId, string paymentMethodName, decimal amountPaid, string transactionRef, Guid cashierId)
    {
        var receipt = new PaymentReceipt(Id, PatientId, paymentMethodId, paymentMethodName, amountPaid, transactionRef, cashierId);
        receipts.Add(receipt);

        PaidAmount += amountPaid;
        if (OutstandingBalance <= 0)
        {
            InvoiceStatusStateMachine.ValidateTransition(Status, InvoiceStatus.PaidInFull);
            Status = InvoiceStatus.PaidInFull;
            PaidAt = DateTimeOffset.UtcNow;
        }
        else
        {
            InvoiceStatusStateMachine.ValidateTransition(Status, InvoiceStatus.PartiallyPaid);
            Status = InvoiceStatus.PartiallyPaid;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("PAYMENT_RECEIVED", $"Received ${amountPaid} via {paymentMethodName}. Receipt: {receipt.ReceiptNumber}. Outstanding: ${OutstandingBalance}.", cashierId.ToString());
        return receipt;
    }

    private void RecalculateTotals()
    {
        SubTotal = lineItems.Sum(x => x.SubTotal);
        TaxAmount = lineItems.Sum(x => x.TaxAmount);
        TotalAmount = Math.Max(0.0m, SubTotal + TaxAmount - DiscountAmount);
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new BillingTimelineEvent(Id, eventCode, description, performedBy));
    }
}
