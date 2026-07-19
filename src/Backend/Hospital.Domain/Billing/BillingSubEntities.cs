using Hospital.Domain.Billing.Common;

namespace Hospital.Domain.Billing;

public sealed class InvoiceLineItem
{
    private InvoiceLineItem()
    {
        ItemCode = string.Empty;
        ItemDescription = string.Empty;
        Category = ChargeCategory.Consultation;
    }

    public InvoiceLineItem(
        Guid billingInvoiceId,
        ChargeCategory category,
        string itemCode,
        string itemDescription,
        int quantity,
        decimal unitPrice,
        decimal taxRate = 0.0m)
    {
        Id = Guid.NewGuid();
        BillingInvoiceId = billingInvoiceId;
        Category = category;
        ItemCode = itemCode?.Trim().ToUpperInvariant() ?? string.Empty;
        ItemDescription = itemDescription?.Trim() ?? string.Empty;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TaxRate = taxRate;
        SubTotal = quantity * unitPrice;
        TaxAmount = SubTotal * (taxRate / 100.0m);
        TotalAmount = SubTotal + TaxAmount;
    }

    public Guid Id { get; private set; }

    public Guid BillingInvoiceId { get; private set; }

    public ChargeCategory Category { get; private set; }

    public string ItemCode { get; private set; }

    public string ItemDescription { get; private set; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal TaxRate { get; private set; }

    public decimal SubTotal { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal TotalAmount { get; private set; }
}

public sealed class InsuranceClaim
{
    private InsuranceClaim()
    {
        ClaimNumber = string.Empty;
        InsuranceProviderName = string.Empty;
        PolicyNumber = string.Empty;
        Status = ClaimStatus.PendingSubmission;
    }

    public InsuranceClaim(
        Guid billingInvoiceId,
        Guid patientId,
        string insuranceProviderName,
        string policyNumber,
        decimal claimAmount,
        string? preAuthCode = null)
    {
        Id = Guid.NewGuid();
        BillingInvoiceId = billingInvoiceId;
        PatientId = patientId;
        ClaimNumber = $"CLM-2026-{Random.Shared.Next(10000, 99999)}";
        InsuranceProviderName = insuranceProviderName?.Trim() ?? string.Empty;
        PolicyNumber = policyNumber?.Trim() ?? string.Empty;
        PreAuthCode = preAuthCode?.Trim();
        ClaimAmount = claimAmount;
        Status = ClaimStatus.Submitted;
        SubmittedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid BillingInvoiceId { get; private set; }

    public Guid PatientId { get; private set; }

    public string ClaimNumber { get; private set; }

    public string InsuranceProviderName { get; private set; }

    public string PolicyNumber { get; private set; }

    public string? PreAuthCode { get; private set; }

    public decimal ClaimAmount { get; private set; }

    public decimal ApprovedAmount { get; private set; }

    public decimal DeniedAmount { get; private set; }

    public decimal PatientCopay { get; private set; }

    public decimal Deductible { get; private set; }

    public ClaimStatus Status { get; private set; }

    public DateTimeOffset SubmittedAt { get; private set; }

    public DateTimeOffset? AdjudicatedAt { get; private set; }

    public void AdjudicateClaim(decimal approvedAmount, decimal patientCopay, decimal deductible)
    {
        ClaimStatusStateMachine.ValidateTransition(Status, ClaimStatus.Approved);
        ApprovedAmount = approvedAmount;
        DeniedAmount = Math.Max(0.0m, ClaimAmount - approvedAmount);
        PatientCopay = patientCopay;
        Deductible = deductible;
        Status = ClaimStatus.Approved;
        AdjudicatedAt = DateTimeOffset.UtcNow;
    }

    public void SettleClaim()
    {
        ClaimStatusStateMachine.ValidateTransition(Status, ClaimStatus.Settled);
        Status = ClaimStatus.Settled;
    }
}

public sealed class PaymentReceipt
{
    private PaymentReceipt()
    {
        ReceiptNumber = string.Empty;
        PaymentMethodName = string.Empty;
        TransactionReference = string.Empty;
    }

    public PaymentReceipt(
        Guid billingInvoiceId,
        Guid patientId,
        Guid paymentMethodId,
        string paymentMethodName,
        decimal amountPaid,
        string transactionReference,
        Guid receivedByCashierId)
    {
        Id = Guid.NewGuid();
        BillingInvoiceId = billingInvoiceId;
        PatientId = patientId;
        ReceiptNumber = $"REC-2026-{Random.Shared.Next(10000, 99999)}";
        PaymentMethodId = paymentMethodId;
        PaymentMethodName = paymentMethodName?.Trim() ?? "Cash";
        AmountPaid = amountPaid;
        TransactionReference = transactionReference?.Trim() ?? string.Empty;
        ReceivedByCashierId = receivedByCashierId;
        PaidAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid BillingInvoiceId { get; private set; }

    public Guid PatientId { get; private set; }

    public string ReceiptNumber { get; private set; }

    public Guid PaymentMethodId { get; private set; }

    public string PaymentMethodName { get; private set; }

    public decimal AmountPaid { get; private set; }

    public string TransactionReference { get; private set; }

    public Guid ReceivedByCashierId { get; private set; }

    public DateTimeOffset PaidAt { get; private set; }
}

public sealed class BillingTimelineEvent
{
    private BillingTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public BillingTimelineEvent(Guid billingInvoiceId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        BillingInvoiceId = billingInvoiceId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid BillingInvoiceId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditBillingChange
{
    private AuditBillingChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditBillingChange(
        string entityType,
        Guid entityId,
        string fieldName,
        string? oldValue,
        string? newValue,
        string changedBy,
        string? reason = null,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType?.Trim() ?? "BillingInvoice";
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? string.Empty;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedBy = changedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        TenantId = tenantId;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public string FieldName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; }

    public string? Reason { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}

public sealed class BillingOutboxMessage
{
    private BillingOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public BillingOutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "BILLING_EVENT";
        PayloadJson = payloadJson;
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EventType { get; private set; }

    public string PayloadJson { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
