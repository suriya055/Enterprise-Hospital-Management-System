using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Models;

namespace Hospital.Application.Patient.Abstractions;

public interface IMrnGenerator
{
    Task<string> GenerateMrnAsync(CancellationToken cancellationToken = default);
}

public interface IPatientIdentityResolutionService
{
    Task<List<DuplicateMatchResult>> FindDuplicatesAsync(RegisterPatientRequest request, CancellationToken cancellationToken = default);
}

public interface IPatientSearchEngine
{
    Task<PagedResult<PatientDto>> SearchPatientsAsync(string? searchTerm, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}

public interface IPatientInsuranceIntegration
{
    Task<bool> VerifyCoverageAsync(Guid patientId, string insurancePolicyNumber, CancellationToken cancellationToken = default);
}

public interface IPatientEmrIntegration
{
    Task RecordEncounterSnapshotAsync(Guid patientId, string encounterDetails, CancellationToken cancellationToken = default);
}
