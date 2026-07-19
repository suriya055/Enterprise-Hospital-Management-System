using Hospital.Domain.Appointment.Common;
using Hospital.Domain.Appointment.ValueObjects;
using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.Appointment;

public sealed class Appointment : MasterEntity
{
    private readonly List<AppointmentTimelineEvent> timelineEvents = [];

    private Appointment()
    {
        AppointmentNumber = string.Empty;
        FacilityTimeZone = "UTC";
        Status = AppointmentStatus.Booked;
        Type = AppointmentType.NewPatient;
        Channel = AppointmentChannel.WalkIn;
        Priority = AppointmentPriority.Routine;
    }

    public Appointment(
        string appointmentNumber,
        Guid patientId,
        Guid doctorProfileId,
        Guid departmentId,
        Guid? roomId,
        DateTime appointmentDate,
        DateTimeOffset startUtc,
        DateTimeOffset endUtc,
        AppointmentType type = AppointmentType.NewPatient,
        AppointmentChannel channel = AppointmentChannel.WalkIn,
        AppointmentPriority priority = AppointmentPriority.Routine,
        bool isTeleconsultation = false,
        string facilityTimeZone = "UTC",
        Guid? tenantId = null)
        : base(Guid.NewGuid(), appointmentNumber, $"Appointment {appointmentNumber}", "Clinical Appointment Orchestration", 0, tenantId)
    {
        AppointmentNumber = string.IsNullOrWhiteSpace(appointmentNumber) ? throw new ArgumentException("Appointment number cannot be empty.", nameof(appointmentNumber)) : appointmentNumber.Trim().ToUpperInvariant();
        PatientId = patientId;
        DoctorProfileId = doctorProfileId;
        DepartmentId = departmentId;
        RoomId = roomId;
        AppointmentDate = appointmentDate.Date;
        StartUtc = startUtc;
        EndUtc = endUtc;
        DurationMinutes = (int)(endUtc - startUtc).TotalMinutes;
        Type = type;
        Channel = channel;
        Priority = priority;
        IsTeleconsultation = isTeleconsultation;
        FacilityTimeZone = facilityTimeZone;
        Status = AppointmentStatus.Booked;

        if (isTeleconsultation)
        {
            TeleconsultationMeetingUrl = $"https://telehealth.hospital.org/meet/{Id}";
            AccessPasscode = Random.Shared.Next(100000, 999999).ToString();
        }

        AddTimelineEvent("APPOINTMENT_BOOKED", $"Booked {type} appointment via {channel} for Patient {patientId} with Doctor {doctorProfileId}.");
    }

    public string AppointmentNumber { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public Guid? RoomId { get; private set; }

    public DateTime AppointmentDate { get; private set; }

    public DateTimeOffset StartUtc { get; private set; }

    public DateTimeOffset EndUtc { get; private set; }

    public int DurationMinutes { get; private set; }

    public AppointmentStatus Status { get; private set; }

    public AppointmentType Type { get; private set; }

    public AppointmentChannel Channel { get; private set; }

    public AppointmentPriority Priority { get; private set; }

    public int QueueNumber { get; private set; }

    public int QueuePosition { get; private set; }

    public int EstimatedWaitTimeMinutes { get; private set; }

    public bool IsTeleconsultation { get; private set; }

    public string? TeleconsultationMeetingUrl { get; private set; }

    public string? AccessPasscode { get; private set; }

    public string FacilityTimeZone { get; private set; }

    public Guid? CancellationReasonId { get; private set; }

    public CancelledByCategory? CancelledByCategory { get; private set; }

    public string? CancellationNote { get; private set; }

    public DateTimeOffset? CancelledAt { get; private set; }

    public string? CancelledBy { get; private set; }

    public IReadOnlyCollection<AppointmentTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void TransitionStatus(AppointmentStatus newStatus, string? reason = null, string? updatedBy = null)
    {
        AppointmentStatusStateMachine.ValidateTransition(Status, newStatus);
        AppointmentStatus oldStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent("STATUS_CHANGED", $"Status changed from {oldStatus} to {newStatus}. Reason: {reason ?? "N/A"}", updatedBy);
    }

    public void UpdateQueue(int queueNumber, int position, int waitTimeMinutes)
    {
        QueueNumber = queueNumber;
        QueuePosition = position;
        EstimatedWaitTimeMinutes = waitTimeMinutes;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddTimelineEvent("QUEUE_UPDATED", $"Assigned Queue #{queueNumber}, position {position}, est wait {waitTimeMinutes} mins.");
    }

    public void Cancel(CancelledByCategory category, Guid? reasonId, string? note, string? cancelledBy)
    {
        TransitionStatus(AppointmentStatus.Cancelled, note, cancelledBy);
        CancelledByCategory = category;
        CancellationReasonId = reasonId;
        CancellationNote = note;
        CancelledAt = DateTimeOffset.UtcNow;
        CancelledBy = cancelledBy;
    }

    public void Reschedule(DateTime newDate, DateTimeOffset newStartUtc, DateTimeOffset newEndUtc, string? rescheduledBy = null)
    {
        AppointmentDate = newDate.Date;
        StartUtc = newStartUtc;
        EndUtc = newEndUtc;
        DurationMinutes = (int)(newEndUtc - newStartUtc).TotalMinutes;
        TransitionStatus(AppointmentStatus.Rescheduled, "Appointment rescheduled", rescheduledBy);
    }

    public bool IsReadyForConsultation()
    {
        return Status == AppointmentStatus.CheckedIn || Status == AppointmentStatus.Waiting;
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new AppointmentTimelineEvent(Id, eventCode, description, performedBy));
    }
}
