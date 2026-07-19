using Hospital.Application.Doctor.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Doctor.Common;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Doctor.Services;

public interface IDoctorCoreService
{
    Task<Result<PagedResult<DoctorProfileDto>>> SearchDoctorsAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<DoctorDetailDto>> GetDoctorByIdAsync(Guid doctorProfileId, CancellationToken cancellationToken = default);

    Task<Result<DoctorProfileDto>> CreateDoctorProfileAsync(CreateDoctorProfileRequest request, string? createdBy = null, CancellationToken cancellationToken = default);

    Task<Result> TransitionCredentialStatusAsync(Guid doctorProfileId, DoctorCredentialStatus newStatus, string? reason = null, string? updatedBy = null, CancellationToken cancellationToken = default);

    Task<Result> GrantPrivilegeAsync(Guid doctorProfileId, string privilegeCode, string grantedBy, string? reason = null, CancellationToken cancellationToken = default);

    Task<Result> UpdateFeesAsync(Guid doctorProfileId, UpdateDoctorFeeRequest request, string? updatedBy = null, CancellationToken cancellationToken = default);
}
