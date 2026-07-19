using Hospital.Domain.Billing.Common;

namespace Hospital.Application.Billing.Models;

public sealed record BillingInvoiceDto(
    Guid Id,
    string InvoiceNumber,
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? EncounterId,
    InvoiceStatus Status,
    decimal SubTotal,
    decimal TaxAmount,
    decimal DiscountAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal OutstandingBalance,
    DateTimeOffset InvoiceDate,
    DateTimeOffset? PaidAt);

public sealed record BillingInvoiceDetailDto(
    Guid Id,
    string InvoiceNumber,
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? EncounterId,
    InvoiceStatus Status,
    decimal SubTotal,
    decimal TaxAmount,
    decimal DiscountAmount,
    decimal TotalAmount,
    decimal PatientCopayAmount,
    decimal InsuranceCoveredAmount,
    decimal PaidAmount,
    decimal OutstandingBalance,
    DateTimeOffset InvoiceDate,
    DateTimeOffset? PaidAt,
    IReadOnlyList<InvoiceLineItemDto> LineItems,
    IReadOnlyList<InsuranceClaimDto> Claims,
    IReadOnlyList<PaymentReceiptDto> Receipts);

public sealed record InvoiceLineItemDto(
    Guid Id,
    ChargeCategory Category,
    string ItemCode,
    string ItemDescription,
    int Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal SubTotal,
    decimal TaxAmount,
    decimal TotalAmount);

public sealed record InsuranceClaimDto(
    Guid Id,
    string ClaimNumber,
    string InsuranceProviderName,
    string PolicyNumber,
    string? PreAuthCode,
    decimal ClaimAmount,
    decimal ApprovedAmount,
    decimal DeniedAmount,
    decimal PatientCopay,
    decimal Deductible,
    ClaimStatus Status,
    DateTimeOffset SubmittedAt,
    DateTimeOffset? AdjudicatedAt);

public sealed record PaymentReceiptDto(
    Guid Id,
    string ReceiptNumber,
    Guid PaymentMethodId,
    string PaymentMethodName,
    decimal AmountPaid,
    string TransactionReference,
    Guid ReceivedByCashierId,
    DateTimeOffset PaidAt);

public sealed record CreateInvoiceRequest(
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? EncounterId = null,
    decimal DiscountAmount = 0.0m,
    IReadOnlyList<AddLineItemInput>? LineItems = null);

public sealed record AddLineItemInput(
    ChargeCategory Category,
    string ItemCode,
    string ItemDescription,
    int Quantity,
    decimal UnitPrice,
    decimal TaxRate = 0.0m);

public sealed record SubmitClaimRequest(
    string InsuranceProviderName,
    string PolicyNumber,
    string? PreAuthCode = null);

public sealed record RecordPaymentRequest(
    Guid PaymentMethodId,
    string PaymentMethodName,
    decimal AmountPaid,
    string TransactionReference,
    Guid CashierId);
