using Hospital.Domain.Appointment.Common;

namespace Hospital.Application.Appointment.Models;

public sealed record AppointmentDto(
    Guid Id,
    string AppointmentNumber,
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? RoomId,
    DateTime AppointmentDate,
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    int DurationMinutes,
    AppointmentStatus Status,
    AppointmentType Type,
    AppointmentChannel Channel,
    AppointmentPriority Priority,
    int QueueNumber,
    int QueuePosition,
    int EstimatedWaitTimeMinutes,
    bool IsTeleconsultation,
    string? TeleconsultationMeetingUrl);

public sealed record AppointmentDetailDto(
    Guid Id,
    string AppointmentNumber,
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? RoomId,
    DateTime AppointmentDate,
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    int DurationMinutes,
    AppointmentStatus Status,
    AppointmentType Type,
    AppointmentChannel Channel,
    AppointmentPriority Priority,
    int QueueNumber,
    int QueuePosition,
    int EstimatedWaitTimeMinutes,
    bool IsTeleconsultation,
    string? TeleconsultationMeetingUrl,
    string? AccessPasscode,
    string FacilityTimeZone,
    Guid? CancellationReasonId,
    CancelledByCategory? CancelledByCategory,
    string? CancellationNote,
    DateTimeOffset? CancelledAt,
    string? CancelledBy);

public sealed record BookAppointmentRequest(
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? RoomId,
    DateTime AppointmentDate,
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    AppointmentType Type = AppointmentType.NewPatient,
    AppointmentChannel Channel = AppointmentChannel.WalkIn,
    AppointmentPriority Priority = AppointmentPriority.Routine,
    bool IsTeleconsultation = false);

public sealed record RescheduleAppointmentRequest(
    DateTime NewDate,
    DateTimeOffset NewStartUtc,
    DateTimeOffset NewEndUtc);

public sealed record CalendarSlotDto(
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    bool IsAvailable,
    Guid? AppointmentId,
    string? PatientName,
    AppointmentStatus? Status);

public sealed record CalendarProjectionDto(
    Guid DoctorProfileId,
    DateTime ProjectionDate,
    IReadOnlyList<CalendarSlotDto> Slots);
