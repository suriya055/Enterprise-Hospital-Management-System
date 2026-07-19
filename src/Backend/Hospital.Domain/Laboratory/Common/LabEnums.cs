namespace Hospital.Domain.Laboratory.Common;

public enum LabOrderStatus
{
    Requested = 0,
    SpecimenCollected = 1,
    ReceivedInLab = 2,
    InTesting = 3,
    Completed = 4,
    Cancelled = 5,
}

public enum LabOrderPriority
{
    Routine = 0,
    Urgent = 1,
    Stat = 2,
}

public enum SpecimenType
{
    Blood = 0,
    Urine = 1,
    Sputum = 2,
    Csf = 3,
    Tissue = 4,
    Stool = 5,
    Swab = 6,
    SynovialFluid = 7,
}

public enum SpecimenStatus
{
    PendingCollection = 0,
    Collected = 1,
    ReceivedInLab = 2,
    Processing = 3,
    Rejected = 4,
}

public enum LabResultStatus
{
    Pending = 0,
    Entered = 1,
    VerifiedByTechnician = 2,
    ApprovedByPathologist = 3,
    Published = 4,
}

public enum AbnormalFlag
{
    Normal = 0,
    Abnormal = 1,
    CriticalLow = 2,
    CriticalHigh = 3,
}

public static class LabResultStatusStateMachine
{
    private static readonly Dictionary<LabResultStatus, HashSet<LabResultStatus>> AllowedTransitions = new()
    {
        { LabResultStatus.Pending, [LabResultStatus.Entered] },
        { LabResultStatus.Entered, [LabResultStatus.VerifiedByTechnician] },
        { LabResultStatus.VerifiedByTechnician, [LabResultStatus.ApprovedByPathologist] },
        { LabResultStatus.ApprovedByPathologist, [LabResultStatus.Published] },
        { LabResultStatus.Published, [] },
    };

    public static bool CanTransition(LabResultStatus currentStatus, LabResultStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<LabResultStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(LabResultStatus currentStatus, LabResultStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid lab result status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
