namespace Hospital.Domain.Patient.Common;

public enum PatientStatus
{
    Draft = 0,
    Registered = 1,
    Active = 2,
    Inactive = 3,
    Merged = 4,
    Archived = 5,
    Deceased = 6,
}

public static class PatientStatusStateMachine
{
    private static readonly Dictionary<PatientStatus, HashSet<PatientStatus>> AllowedTransitions = new()
    {
        { PatientStatus.Draft, [PatientStatus.Registered] },
        { PatientStatus.Registered, [PatientStatus.Active, PatientStatus.Inactive, PatientStatus.Merged, PatientStatus.Archived, PatientStatus.Deceased] },
        { PatientStatus.Active, [PatientStatus.Inactive, PatientStatus.Merged, PatientStatus.Archived, PatientStatus.Deceased] },
        { PatientStatus.Inactive, [PatientStatus.Active, PatientStatus.Merged, PatientStatus.Archived, PatientStatus.Deceased] },
        { PatientStatus.Merged, [PatientStatus.Archived] },
        { PatientStatus.Archived, [PatientStatus.Active] },
        { PatientStatus.Deceased, [] },
    };

    public static bool CanTransition(PatientStatus currentStatus, PatientStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<PatientStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(PatientStatus currentStatus, PatientStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid patient status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
