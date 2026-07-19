using Hospital.Application.Employee.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Employee;
using Hospital.Domain.Employee.Common;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Employee.Services;

public interface IEmployeeCoreService
{
    Task<Result<PagedResult<EmployeeDto>>> SearchEmployeesAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<EmployeeDetailDto>> GetEmployeeByIdAsync(Guid employeeId, CancellationToken cancellationToken = default);

    Task<Result<EmployeeDto>> CreateEmployeeAsync(CreateEmployeeRequest request, string? createdBy = null, CancellationToken cancellationToken = default);

    Task<Result> TransitionEmployeeStatusAsync(Guid employeeId, EmployeeStatus newStatus, string? reason = null, string? updatedBy = null, CancellationToken cancellationToken = default);

    Task<Result> TransferEmployeeAsync(Guid employeeId, TransferEmployeeRequest request, string? updatedBy = null, CancellationToken cancellationToken = default);
}
