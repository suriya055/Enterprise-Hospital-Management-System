namespace Hospital.Domain.Appointment;

public sealed class AppointmentSlot
{
    private AppointmentSlot()
    {
        ReservedBySessionId = string.Empty;
    }

    public AppointmentSlot(Guid doctorProfileId, DateTime slotDate, DateTimeOffset startUtc, DateTimeOffset endUtc)
    {
        Id = Guid.NewGuid();
        DoctorProfileId = doctorProfileId;
        SlotDate = slotDate.Date;
        StartUtc = startUtc;
        EndUtc = endUtc;
        IsLocked = false;
        ReservedBySessionId = string.Empty;
    }

    public Guid Id { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public DateTime SlotDate { get; private set; }

    public DateTimeOffset StartUtc { get; private set; }

    public DateTimeOffset EndUtc { get; private set; }

    public bool IsLocked { get; private set; }

    public DateTimeOffset? HoldExpiresAt { get; private set; }

    public string ReservedBySessionId { get; private set; }

    public void AcquireLock(string sessionId, TimeSpan duration)
    {
        IsLocked = true;
        ReservedBySessionId = sessionId;
        HoldExpiresAt = DateTimeOffset.UtcNow.Add(duration);
    }

    public void ReleaseLock()
    {
        IsLocked = false;
        ReservedBySessionId = string.Empty;
        HoldExpiresAt = null;
    }
}

public sealed class AppointmentWaitingList
{
    private AppointmentWaitingList()
    {
        ContactPhone = string.Empty;
    }

    public AppointmentWaitingList(
        Guid patientId,
        Guid doctorProfileId,
        Guid departmentId,
        DateTime preferredDate,
        int priorityScore = 1,
        string? contactPhone = null)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        DoctorProfileId = doctorProfileId;
        DepartmentId = departmentId;
        PreferredDate = preferredDate.Date;
        PriorityScore = priorityScore;
        ContactPhone = contactPhone ?? string.Empty;
        IsFulfilled = false;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public DateTime PreferredDate { get; private set; }

    public int PriorityScore { get; private set; }

    public string ContactPhone { get; private set; }

    public bool IsFulfilled { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public void MarkFulfilled()
    {
        IsFulfilled = true;
    }
}

public sealed class RecurringAppointmentSeries
{
    private readonly List<RecurringSeriesException> exceptions = [];

    private RecurringAppointmentSeries()
    {
        RecurrenceRule = "WEEKLY";
    }

    public RecurringAppointmentSeries(
        Guid patientId,
        Guid doctorProfileId,
        DateTime startDate,
        DateTime endDate,
        string recurrenceRule = "WEEKLY")
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        DoctorProfileId = doctorProfileId;
        StartDate = startDate.Date;
        EndDate = endDate.Date;
        RecurrenceRule = recurrenceRule;
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public DateTime StartDate { get; private set; }

    public DateTime EndDate { get; private set; }

    public string RecurrenceRule { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public IReadOnlyCollection<RecurringSeriesException> Exceptions => exceptions.AsReadOnly();

    public void AddException(DateTime exceptionDate, string reason)
    {
        exceptions.Add(new RecurringSeriesException(Id, exceptionDate, reason));
    }
}

public sealed class RecurringSeriesException
{
    private RecurringSeriesException()
    {
        Reason = string.Empty;
    }

    public RecurringSeriesException(Guid seriesId, DateTime exceptionDate, string reason)
    {
        Id = Guid.NewGuid();
        SeriesId = seriesId;
        ExceptionDate = exceptionDate.Date;
        Reason = reason?.Trim() ?? "SKIP";
    }

    public Guid Id { get; private set; }

    public Guid SeriesId { get; private set; }

    public DateTime ExceptionDate { get; private set; }

    public string Reason { get; private set; }
}

public sealed class AppointmentResourceAssignment
{
    private AppointmentResourceAssignment()
    {
        ResourceType = string.Empty;
    }

    public AppointmentResourceAssignment(Guid appointmentId, string resourceType, Guid resourceId)
    {
        Id = Guid.NewGuid();
        AppointmentId = appointmentId;
        ResourceType = resourceType?.Trim().ToUpperInvariant() ?? "EQUIPMENT";
        ResourceId = resourceId;
        AssignedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid AppointmentId { get; private set; }

    public string ResourceType { get; private set; }

    public Guid ResourceId { get; private set; }

    public DateTimeOffset AssignedAt { get; private set; }
}

public sealed class AppointmentTimelineEvent
{
    private AppointmentTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public AppointmentTimelineEvent(Guid appointmentId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        AppointmentId = appointmentId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid AppointmentId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditAppointmentChange
{
    private AuditAppointmentChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditAppointmentChange(
        string entityType,
        Guid entityId,
        string fieldName,
        string? oldValue,
        string? newValue,
        string changedBy,
        string? reason = null,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType?.Trim() ?? "Appointment";
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? string.Empty;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedBy = changedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        TenantId = tenantId;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public string FieldName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; }

    public string? Reason { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}

public sealed class AppointmentOutboxMessage
{
    private AppointmentOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public AppointmentOutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "APPOINTMENT_EVENT";
        PayloadJson = payloadJson;
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EventType { get; private set; }

    public string PayloadJson { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
