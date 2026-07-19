namespace Hospital.Domain.Pharmacy.Common;

public enum PharmacyOrderStatus
{
    Received = 0,
    PharmacistVerified = 1,
    InventoryAllocated = 2,
    Dispensed = 3,
    HandedToPatient = 4,
    Cancelled = 5,
}

public enum PharmacyOrderPriority
{
    Routine = 0,
    Urgent = 1,
    Stat = 2,
}

public enum VerificationStatus
{
    PendingReview = 0,
    Verified = 1,
    Rejected = 2,
    OnHold = 3,
}

public static class PharmacyOrderStatusStateMachine
{
    private static readonly Dictionary<PharmacyOrderStatus, HashSet<PharmacyOrderStatus>> AllowedTransitions = new()
    {
        { PharmacyOrderStatus.Received, [PharmacyOrderStatus.PharmacistVerified, PharmacyOrderStatus.Cancelled] },
        { PharmacyOrderStatus.PharmacistVerified, [PharmacyOrderStatus.InventoryAllocated, PharmacyOrderStatus.Dispensed, PharmacyOrderStatus.Cancelled] },
        { PharmacyOrderStatus.InventoryAllocated, [PharmacyOrderStatus.Dispensed, PharmacyOrderStatus.Cancelled] },
        { PharmacyOrderStatus.Dispensed, [PharmacyOrderStatus.HandedToPatient] },
        { PharmacyOrderStatus.HandedToPatient, [] },
        { PharmacyOrderStatus.Cancelled, [] },
    };

    public static bool CanTransition(PharmacyOrderStatus currentStatus, PharmacyOrderStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<PharmacyOrderStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(PharmacyOrderStatus currentStatus, PharmacyOrderStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid pharmacy order status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
