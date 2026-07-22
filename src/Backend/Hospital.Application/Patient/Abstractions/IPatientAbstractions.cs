using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Models;
using Hospital.Domain.Patient;

namespace Hospital.Application.Patient.Abstractions;

public interface IPatientRepository
{
    Task<Domain.Patient.Patient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Domain.Patient.Patient?> GetByMrnAsync(string mrn, CancellationToken cancellationToken = default);

    Task<PagedResult<PatientDto>> SearchAsync(string? searchTerm, string? genderFilter, string? statusFilter, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    Task<List<DuplicateMatchResult>> CheckDuplicatesAsync(string firstName, string lastName, DateTimeOffset dateOfBirth, string? nationalId, string? phone, CancellationToken cancellationToken = default);

    Task AddAsync(Domain.Patient.Patient patient, CancellationToken cancellationToken = default);

    Task UpdateAsync(Domain.Patient.Patient patient, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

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
