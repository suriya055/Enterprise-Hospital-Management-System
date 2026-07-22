using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Models;
using Hospital.Domain.Patient.Common;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Patient.Services;

public interface IPatientCoreService
{
    Task<Result<PagedResult<PatientDto>>> SearchPatientsAsync(string? searchTerm, string? genderFilter, string? statusFilter, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<PatientDto>>> SearchPatientsAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<PatientDetailDto>> GetPatientByIdAsync(Guid patientId, CancellationToken cancellationToken = default);

    Task<Result<List<DuplicateMatchResult>>> CheckDuplicatesAsync(CheckDuplicateRequest request, CancellationToken cancellationToken = default);

    Task<Result<PatientDto>> RegisterPatientAsync(RegisterPatientRequest request, string? createdBy = null, CancellationToken cancellationToken = default);

    Task<Result> UpdatePatientDemographicsAsync(Guid patientId, UpdatePatientRequest request, string updatedBy, CancellationToken cancellationToken = default);

    Task<Result> TransitionPatientStatusAsync(Guid patientId, PatientStatus newStatus, string? reason = null, string? updatedBy = null, CancellationToken cancellationToken = default);

    Task<Result> RecordConsentAsync(Guid patientId, string consentType, bool isGranted, string? updatedBy = null, CancellationToken cancellationToken = default);

    Task<Result> MergePatientsAsync(MergePatientRequest request, CancellationToken cancellationToken = default);
}
