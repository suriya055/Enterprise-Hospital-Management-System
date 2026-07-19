using Hospital.Application.EMR.Models;
using Hospital.Application.MasterData.Models;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.EMR.Services;

public interface IDrugAllergyAlertEngine
{
    Task<IReadOnlyList<AllergyAlertDto>> CheckDrugAllergiesAsync(Guid patientId, string medicationName, CancellationToken cancellationToken = default);
}

public interface IClinicalEncounterService
{
    Task<Result<PagedResult<ClinicalEncounterDto>>> SearchEncountersAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<EncounterDetailDto>> GetEncounterByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<ClinicalEncounterDto>> StartEncounterAsync(StartEncounterRequest request, string? startedBy = null, CancellationToken cancellationToken = default);

    Task<Result> RecordVitalsAsync(Guid encounterId, RecordVitalsRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateSoapNotesAsync(Guid encounterId, UpdateSoapNotesRequest request, CancellationToken cancellationToken = default);

    Task<Result> AddDiagnosisAsync(Guid encounterId, AddDiagnosisRequest request, CancellationToken cancellationToken = default);

    Task<Result> IssuePrescriptionAsync(Guid encounterId, IssuePrescriptionRequest request, CancellationToken cancellationToken = default);

    Task<Result> SignEncounterAsync(Guid encounterId, Guid doctorId, CancellationToken cancellationToken = default);
}
