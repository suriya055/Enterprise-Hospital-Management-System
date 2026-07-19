using Hospital.Domain.Employee.Common;

namespace Hospital.Application.Employee.Models;

public sealed record EmployeeDto(
    Guid Id,
    string EmployeeNumber,
    string FirstName,
    string LastName,
    string FullName,
    string? OfficialEmail,
    string? OfficialPhone,
    Guid PrimaryDepartmentId,
    Guid DesignationId,
    Guid? ManagerId,
    Guid? UserAccountId,
    EmployeeStatus Status,
    DateTimeOffset JoinDate);

public sealed record EmployeeDetailDto(
    Guid Id,
    string EmployeeNumber,
    string FirstName,
    string LastName,
    string FullName,
    string? OfficialEmail,
    string? OfficialPhone,
    string? PersonalEmail,
    string? PersonalPhone,
    Guid PrimaryDepartmentId,
    Guid DesignationId,
    Guid? ManagerId,
    Guid? UserAccountId,
    EmployeeStatus Status,
    DateTimeOffset JoinDate,
    DateTimeOffset? ConfirmationDate,
    IReadOnlyList<EmployeeAssignmentDto> Assignments,
    IReadOnlyList<EmployeeLicenseDto> Licenses,
    IReadOnlyList<EmployeeDocumentDto> Documents);

public sealed record EmployeeAssignmentDto(
    Guid Id,
    Guid DepartmentId,
    string? DepartmentName,
    Guid? ManagerId,
    string? Reason,
    DateTimeOffset EffectiveFrom,
    DateTimeOffset? EffectiveTo);

public sealed record EmployeeLicenseDto(
    Guid Id,
    string LicenseType,
    string LicenseNumber,
    string GoverningBoard,
    DateTimeOffset IssueDate,
    DateTimeOffset ExpiryDate,
    bool IsVerified,
    bool IsExpired);

public sealed record EmployeeDocumentDto(
    Guid Id,
    string DocumentType,
    string FileName,
    string FileStorageKey,
    long FileSizeBytes,
    DateTimeOffset? ExpiryDate,
    string UploadedBy,
    DateTimeOffset UploadedAt);

public sealed record CreateEmployeeRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    string? OfficialEmail,
    string? OfficialPhone,
    Guid PrimaryDepartmentId,
    Guid DesignationId,
    DateTimeOffset JoinDate);

public sealed record TransferEmployeeRequest(
    Guid TargetDepartmentId,
    string? DepartmentName,
    Guid? NewManagerId,
    string Reason,
    DateTimeOffset EffectiveFrom);

public sealed record ProvisionUserRequest(
    Guid EmployeeId,
    string Username,
    string Email,
    string InitialPassword,
    List<string> RoleCodes);
