namespace Hospital.Application.Employee.Abstractions;

public interface IFileStorageProvider
{
    Task<string> SaveFileAsync(Stream fileStream, string fileName, string category, CancellationToken cancellationToken = default);

    Task<Stream?> GetFileStreamAsync(string fileStorageKey, CancellationToken cancellationToken = default);

    Task DeleteFileAsync(string fileStorageKey, CancellationToken cancellationToken = default);
}

public interface IEmployeeNumberGenerator
{
    Task<string> GenerateEmployeeNumberAsync(CancellationToken cancellationToken = default);
}

public interface ISupervisorHierarchyService
{
    Task<List<Guid>> GetReportingChainAsync(Guid employeeId, CancellationToken cancellationToken = default);
}
