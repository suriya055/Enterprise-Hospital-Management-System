using Hospital.Application.Billing.Models;
using Hospital.Application.MasterData.Models;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Billing.Services;

public interface IInsuranceAdjudicationEngine
{
    Task<InsuranceClaimDto> AdjudicateClaimAsync(Guid claimId, decimal approvedRatePercentage = 80.0m, CancellationToken cancellationToken = default);
}

public interface IBillingService
{
    Task<Result<PagedResult<BillingInvoiceDto>>> SearchInvoicesAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<BillingInvoiceDetailDto>> GetInvoiceByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<BillingInvoiceDto>> CreateInvoiceAsync(CreateInvoiceRequest request, CancellationToken cancellationToken = default);

    Task<Result<InsuranceClaimDto>> SubmitInsuranceClaimAsync(Guid invoiceId, SubmitClaimRequest request, CancellationToken cancellationToken = default);

    Task<Result<PaymentReceiptDto>> RecordPaymentAsync(Guid invoiceId, RecordPaymentRequest request, CancellationToken cancellationToken = default);
}
