namespace Hospital.Domain.Billing.Common;

public enum InvoiceStatus
{
    Draft = 0,
    Generated = 1,
    InsuranceClaimSubmitted = 2,
    PartiallyPaid = 3,
    PaidInFull = 4,
    WrittenOff = 5,
    Cancelled = 6,
}

public enum ChargeCategory
{
    Consultation = 0,
    Laboratory = 1,
    Pharmacy = 2,
    RoomCharge = 3,
    Procedure = 4,
    Miscellaneous = 5,
}

public enum ClaimStatus
{
    PendingSubmission = 0,
    Submitted = 1,
    UnderAdjudication = 2,
    Approved = 3,
    Denied = 4,
    Settled = 5,
}

public static class InvoiceStatusStateMachine
{
    private static readonly Dictionary<InvoiceStatus, HashSet<InvoiceStatus>> AllowedTransitions = new()
    {
        { InvoiceStatus.Draft, [InvoiceStatus.Generated, InvoiceStatus.Cancelled] },
        { InvoiceStatus.Generated, [InvoiceStatus.InsuranceClaimSubmitted, InvoiceStatus.PartiallyPaid, InvoiceStatus.PaidInFull, InvoiceStatus.Cancelled] },
        { InvoiceStatus.InsuranceClaimSubmitted, [InvoiceStatus.PartiallyPaid, InvoiceStatus.PaidInFull, InvoiceStatus.WrittenOff] },
        { InvoiceStatus.PartiallyPaid, [InvoiceStatus.PaidInFull, InvoiceStatus.WrittenOff] },
        { InvoiceStatus.PaidInFull, [] },
        { InvoiceStatus.WrittenOff, [] },
        { InvoiceStatus.Cancelled, [] },
    };

    public static bool CanTransition(InvoiceStatus currentStatus, InvoiceStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<InvoiceStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(InvoiceStatus currentStatus, InvoiceStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid invoice status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}

public static class ClaimStatusStateMachine
{
    private static readonly Dictionary<ClaimStatus, HashSet<ClaimStatus>> AllowedTransitions = new()
    {
        { ClaimStatus.PendingSubmission, [ClaimStatus.Submitted] },
        { ClaimStatus.Submitted, [ClaimStatus.UnderAdjudication, ClaimStatus.Denied] },
        { ClaimStatus.UnderAdjudication, [ClaimStatus.Approved, ClaimStatus.Denied] },
        { ClaimStatus.Approved, [ClaimStatus.Settled] },
        { ClaimStatus.Denied, [] },
        { ClaimStatus.Settled, [] },
    };

    public static bool CanTransition(ClaimStatus currentStatus, ClaimStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<ClaimStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(ClaimStatus currentStatus, ClaimStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid insurance claim status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
