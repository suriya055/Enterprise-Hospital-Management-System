using Hospital.Application.Appointment.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Appointment.Common;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Appointment.Services;

public interface IAppointmentConflictEngine
{
    Task<bool> HasConflictAsync(Guid doctorProfileId, Guid? roomId, DateTimeOffset startUtc, DateTimeOffset endUtc, Guid? excludeAppointmentId = null, CancellationToken cancellationToken = default);
}

public interface ICalendarProjectionService
{
    Task<CalendarProjectionDto> GetDoctorCalendarProjectionAsync(Guid doctorProfileId, DateTime date, CancellationToken cancellationToken = default);
}

public interface IAppointmentWaitingListManager
{
    Task<Result<Guid>> AddToWaitingListAsync(Guid patientId, Guid doctorProfileId, Guid departmentId, DateTime preferredDate, CancellationToken cancellationToken = default);

    Task<Result> AutoBackfillOnCancellationAsync(Guid doctorProfileId, DateTime slotDate, DateTimeOffset startUtc, DateTimeOffset endUtc, CancellationToken cancellationToken = default);
}

public interface IAppointmentService
{
    Task<Result<PagedResult<AppointmentDto>>> SearchAppointmentsAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<AppointmentDetailDto>> GetAppointmentByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<AppointmentDto>> BookAppointmentAsync(BookAppointmentRequest request, string? bookedBy = null, CancellationToken cancellationToken = default);

    Task<Result> TransitionStatusAsync(Guid appointmentId, AppointmentStatus newStatus, string? reason = null, string? updatedBy = null, CancellationToken cancellationToken = default);

    Task<Result> CancelAppointmentAsync(Guid appointmentId, CancelledByCategory category, Guid? reasonId, string? note, string? cancelledBy = null, CancellationToken cancellationToken = default);

    Task<Result> RescheduleAppointmentAsync(Guid appointmentId, RescheduleAppointmentRequest request, string? rescheduledBy = null, CancellationToken cancellationToken = default);
}
