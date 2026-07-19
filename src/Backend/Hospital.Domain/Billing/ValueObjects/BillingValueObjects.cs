namespace Hospital.Domain.Billing.ValueObjects;

public sealed record ChargeCalculation(
    decimal SubTotal,
    decimal TaxAmount,
    decimal DiscountAmount,
    decimal TotalAmount);

public sealed record InsuranceCoPayDetails(
    decimal CopayAmount,
    decimal DeductibleAmount,
    decimal CoveredAmount);

public sealed record PaymentReceiptSummary(
    string ReceiptNumber,
    decimal AmountPaid,
    string PaymentMethodName,
    DateTimeOffset PaidAt);
