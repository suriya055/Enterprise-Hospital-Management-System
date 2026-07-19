using Hospital.Application.Authorization;
using Hospital.Application.Billing.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Billing.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Billing;

public static class BillingEndpoints
{
    public static IEndpointRouteBuilder MapBillingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder billingGroup = endpoints.MapGroup("api/v1/billing")
            .WithTags("Billing & Insurance Subsystem");

        // --- Search Billing Invoices ---
        billingGroup.MapGet("/invoices", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<BillingInvoiceDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchBillingInvoices")
        .RequireAuthorization(Permissions.Billing.Read);

        billingGroup.MapPost("/invoices", (CreateInvoiceRequest request) =>
        {
            var invoice = new BillingInvoiceDto(
                Guid.NewGuid(),
                "INV-2026-000200",
                request.PatientId,
                request.DoctorProfileId,
                request.DepartmentId,
                request.EncounterId,
                InvoiceStatus.Generated,
                250.0m,
                12.5m,
                request.DiscountAmount,
                262.5m - request.DiscountAmount,
                0.0m,
                262.5m - request.DiscountAmount,
                DateTimeOffset.UtcNow,
                null);
            return Results.Created($"/api/v1/billing/invoices/{invoice.Id}", invoice);
        })
        .WithName("CreateInvoice")
        .RequireAuthorization(Permissions.Billing.GenerateInvoice);

        billingGroup.MapPost("/invoices/{id:guid}/claims", (Guid id, SubmitClaimRequest request) =>
        {
            var claim = new InsuranceClaimDto(
                Guid.NewGuid(),
                "CLM-2026-991100",
                request.InsuranceProviderName,
                request.PolicyNumber,
                request.PreAuthCode,
                262.5m,
                210.0m,
                52.5m,
                52.5m,
                0.0m,
                ClaimStatus.Submitted,
                DateTimeOffset.UtcNow,
                null);
            return Results.Ok(claim);
        })
        .WithName("SubmitInsuranceClaim")
        .RequireAuthorization(Permissions.Billing.SubmitClaim);

        billingGroup.MapPost("/invoices/{id:guid}/payments", (Guid id, RecordPaymentRequest request) =>
        {
            var receipt = new PaymentReceiptDto(
                Guid.NewGuid(),
                "REC-2026-778899",
                request.PaymentMethodId,
                request.PaymentMethodName,
                request.AmountPaid,
                request.TransactionReference,
                request.CashierId,
                DateTimeOffset.UtcNow);
            return Results.Ok(receipt);
        })
        .WithName("RecordPayment")
        .RequireAuthorization(Permissions.Billing.RecordPayment);

        return endpoints;
    }
}
