using Hospital.Application.Doctor.Models;
using Hospital.Application.MasterData.Models;

namespace Hospital.Application.Doctor.Abstractions;

public interface IDoctorAvailabilityProvider
{
    Task<DoctorAvailabilityMetadata?> GetDoctorAvailabilityMetadataAsync(Guid doctorProfileId, CancellationToken cancellationToken = default);
}

public interface IDoctorDirectoryService
{
    Task<PagedResult<DoctorProfileDto>> SearchDoctorsAsync(string? searchTerm, Guid? specialtyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}

public sealed record DoctorAvailabilityMetadata(
    Guid DoctorProfileId,
    int SlotDurationMinutes,
    int MaxDailyAppointments,
    bool IsAvailableForBooking);
