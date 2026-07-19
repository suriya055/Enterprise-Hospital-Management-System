namespace Hospital.Domain.Employee.Common;

public enum EmployeeStatus
{
    Draft = 0,
    Hired = 1,
    Probation = 2,
    Confirmed = 3,
    Transferred = 4,
    Suspended = 5,
    Resigned = 6,
    Terminated = 7,
    Retired = 8,
    Rehired = 9,
}

public static class EmployeeStatusStateMachine
{
    private static readonly Dictionary<EmployeeStatus, HashSet<EmployeeStatus>> AllowedTransitions = new()
    {
        { EmployeeStatus.Draft, [EmployeeStatus.Hired] },
        { EmployeeStatus.Hired, [EmployeeStatus.Probation, EmployeeStatus.Confirmed, EmployeeStatus.Resigned, EmployeeStatus.Terminated] },
        { EmployeeStatus.Probation, [EmployeeStatus.Confirmed, EmployeeStatus.Resigned, EmployeeStatus.Terminated, EmployeeStatus.Suspended] },
        { EmployeeStatus.Confirmed, [EmployeeStatus.Transferred, EmployeeStatus.Suspended, EmployeeStatus.Resigned, EmployeeStatus.Terminated, EmployeeStatus.Retired] },
        { EmployeeStatus.Transferred, [EmployeeStatus.Confirmed, EmployeeStatus.Suspended, EmployeeStatus.Resigned, EmployeeStatus.Terminated] },
        { EmployeeStatus.Suspended, [EmployeeStatus.Confirmed, EmployeeStatus.Resigned, EmployeeStatus.Terminated] },
        { EmployeeStatus.Resigned, [EmployeeStatus.Rehired] },
        { EmployeeStatus.Terminated, [EmployeeStatus.Rehired] },
        { EmployeeStatus.Retired, [EmployeeStatus.Rehired] },
        { EmployeeStatus.Rehired, [EmployeeStatus.Probation, EmployeeStatus.Confirmed] },
    };

    public static bool CanTransition(EmployeeStatus currentStatus, EmployeeStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<EmployeeStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(EmployeeStatus currentStatus, EmployeeStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid employment status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
