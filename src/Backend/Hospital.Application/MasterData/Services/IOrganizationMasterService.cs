using Hospital.Application.MasterData.Abstractions;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.MasterData.Organization;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.MasterData.Services;

public interface IOrganizationMasterService
{
    Task<Result<HospitalProfile>> GetHospitalProfileAsync(CancellationToken cancellationToken = default);

    Task<Result<HospitalProfile>> UpdateHospitalProfileAsync(
        string name,
        string description,
        string registrationNumber,
        string licenseNumber,
        string taxId,
        string email,
        string phone,
        string website,
        string timeZone,
        string currencyCode,
        string operationalStatus,
        string? emergencyPhone = null,
        string? logoUrl = null,
        CancellationToken cancellationToken = default);

    Task<Result<PagedResult<Department>>> GetDepartmentsAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<Department>> CreateDepartmentAsync(string code, string name, string description, Guid? parentDepartmentId = null, int displayOrder = 0, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<Room>>> GetRoomsAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<Room>> CreateRoomAsync(string code, string name, string description, Guid wardId, string roomType = "STANDARD", int bedCapacity = 1, int displayOrder = 0, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<Bed>>> GetBedsAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<Bed>> CreateBedAsync(string code, string name, string description, Guid roomId, string bedStatus = "AVAILABLE", int displayOrder = 0, CancellationToken cancellationToken = default);

    Task<Result> DeleteDepartmentAsync(Guid departmentId, string deletedBy, CancellationToken cancellationToken = default);
}
