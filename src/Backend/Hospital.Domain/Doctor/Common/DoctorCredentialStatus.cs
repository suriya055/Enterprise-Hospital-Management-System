namespace Hospital.Domain.Doctor.Common;

public enum DoctorCredentialStatus
{
    Pending = 0,
    UnderReview = 1,
    Approved = 2,
    Suspended = 3,
    Expired = 4,
    Revoked = 5,
    Renewed = 6,
}

public static class DoctorCredentialStatusStateMachine
{
    private static readonly Dictionary<DoctorCredentialStatus, HashSet<DoctorCredentialStatus>> AllowedTransitions = new()
    {
        { DoctorCredentialStatus.Pending, [DoctorCredentialStatus.UnderReview] },
        { DoctorCredentialStatus.UnderReview, [DoctorCredentialStatus.Approved, DoctorCredentialStatus.Revoked] },
        { DoctorCredentialStatus.Approved, [DoctorCredentialStatus.Suspended, DoctorCredentialStatus.Expired, DoctorCredentialStatus.Revoked] },
        { DoctorCredentialStatus.Suspended, [DoctorCredentialStatus.Approved, DoctorCredentialStatus.Revoked] },
        { DoctorCredentialStatus.Expired, [DoctorCredentialStatus.Renewed, DoctorCredentialStatus.Revoked] },
        { DoctorCredentialStatus.Renewed, [DoctorCredentialStatus.Approved] },
        { DoctorCredentialStatus.Revoked, [] },
    };

    public static bool CanTransition(DoctorCredentialStatus currentStatus, DoctorCredentialStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<DoctorCredentialStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(DoctorCredentialStatus currentStatus, DoctorCredentialStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid doctor credential status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
