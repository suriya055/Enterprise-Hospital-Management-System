namespace Hospital.Domain.Appointment.Common;

public enum AppointmentStatus
{
    Booked = 0,
    Confirmed = 1,
    Arrived = 2,
    CheckedIn = 3,
    Waiting = 4,
    InConsultation = 5,
    Completed = 6,
    Cancelled = 7,
    NoShow = 8,
    Rescheduled = 9,
}

public enum AppointmentType
{
    NewPatient = 0,
    FollowUp = 1,
    Procedure = 2,
    Vaccination = 3,
    Emergency = 4,
    Telemedicine = 5,
    HomeVisit = 6,
}

public enum AppointmentChannel
{
    WalkIn = 0,
    Phone = 1,
    Website = 2,
    MobileApp = 3,
    Referral = 4,
    Emergency = 5,
    Reception = 6,
    ExternalApi = 7,
}

public enum AppointmentPriority
{
    Routine = 0,
    Urgent = 1,
    Emergency = 2,
    Vip = 3,
    OccupationalHealth = 4,
}

public enum CancelledByCategory
{
    Patient = 0,
    Doctor = 1,
    Hospital = 2,
    System = 3,
    Weather = 4,
    Emergency = 5,
}

public static class AppointmentStatusStateMachine
{
    private static readonly Dictionary<AppointmentStatus, HashSet<AppointmentStatus>> AllowedTransitions = new()
    {
        { AppointmentStatus.Booked, [AppointmentStatus.Confirmed, AppointmentStatus.Cancelled, AppointmentStatus.Rescheduled] },
        { AppointmentStatus.Confirmed, [AppointmentStatus.Arrived, AppointmentStatus.Cancelled, AppointmentStatus.NoShow, AppointmentStatus.Rescheduled] },
        { AppointmentStatus.Arrived, [AppointmentStatus.CheckedIn, AppointmentStatus.Cancelled] },
        { AppointmentStatus.CheckedIn, [AppointmentStatus.Waiting, AppointmentStatus.Cancelled] },
        { AppointmentStatus.Waiting, [AppointmentStatus.InConsultation, AppointmentStatus.NoShow] },
        { AppointmentStatus.InConsultation, [AppointmentStatus.Completed] },
        { AppointmentStatus.Completed, [] },
        { AppointmentStatus.Cancelled, [] },
        { AppointmentStatus.NoShow, [] },
        { AppointmentStatus.Rescheduled, [] },
    };

    public static bool CanTransition(AppointmentStatus currentStatus, AppointmentStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return AllowedTransitions.TryGetValue(currentStatus, out HashSet<AppointmentStatus>? allowed) && allowed.Contains(newStatus);
    }

    public static void ValidateTransition(AppointmentStatus currentStatus, AppointmentStatus newStatus)
    {
        if (!CanTransition(currentStatus, newStatus))
        {
            throw new InvalidOperationException($"Invalid appointment status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }
}
