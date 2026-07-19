namespace Hospital.Domain.EMR.Common;

public enum EncounterStatus
{
    InProgress = 0,
    UnderReview = 1,
    Finalized = 2,
    Signed = 3,
    Amended = 4,
}

public enum EncounterType
{
    Outpatient = 0,
    Emergency = 1,
    Inpatient = 2,
    Telemedicine = 3,
    HomeVisit = 4,
    Procedure = 5,
    Observation = 6,
}

public enum DiagnosisType
{
    Working = 0,
    Admission = 1,
    Final = 2,
    Differential = 3,
}

public enum DiagnosisCertainty
{
    Suspected = 0,
    Confirmed = 1,
    Refuted = 2,
}

public enum OrderStatus
{
    Requested = 0,
    Accepted = 1,
    InProcess = 2,
    Completed = 3,
    Cancelled = 4,
}

public static class EncounterStatusStateMachine
{
    private static readonly Dictionary<EncounterStatus, HashSet<EncounterStatus>> AllowedTransitions = new()
    {
        { EncounterStatus.InProgress, [EncounterStatus.UnderReview, EncounterStatus.Finalized, EncounterStatus.Signed] },
        { EncounterStatus.UnderReview, [EncounterStatus.InProgress, EncounterStatus.Finalized, EncounterStatus.Signed] },
        { EncounterStatus.Finalized, [EncounterStatus.Signed] },
        { EncounterStatus.Signed, [EncounterStatus.Amended] },
        { EncounterStatus.Amended, [] },
    };

    public static bool CanTransition(EncounterStatus currentStatus, EncounterStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<EncounterStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(EncounterStatus currentStatus, EncounterStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid clinical encounter status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
