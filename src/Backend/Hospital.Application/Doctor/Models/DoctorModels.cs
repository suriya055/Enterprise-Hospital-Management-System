using Hospital.Domain.Doctor.Common;

namespace Hospital.Application.Doctor.Models;

public sealed record DoctorProfileDto(
    Guid Id,
    Guid EmployeeId,
    string DoctorCode,
    string MedicalCouncilRegistrationNumber,
    string LicensingBoard,
    Guid PrimarySpecialtyId,
    decimal OpdConsultationFee,
    decimal FollowUpConsultationFee,
    DoctorCredentialStatus CredentialStatus);

public sealed record DoctorDetailDto(
    Guid Id,
    Guid EmployeeId,
    string DoctorCode,
    string MedicalCouncilRegistrationNumber,
    string LicensingBoard,
    Guid PrimarySpecialtyId,
    decimal OpdConsultationFee,
    decimal FollowUpConsultationFee,
    int DefaultSlotDurationMinutes,
    int MaxDailyAppointments,
    DoctorCredentialStatus CredentialStatus,
    IReadOnlyList<DoctorSpecialtyDto> Specialties,
    IReadOnlyList<DoctorPrivilegeDto> Privileges,
    IReadOnlyList<DoctorCertificationDto> Certifications);

public sealed record DoctorSpecialtyDto(
    Guid Id,
    Guid MedicalSpecialtyId,
    bool IsPrimary);

public sealed record DoctorPrivilegeDto(
    Guid Id,
    string PrivilegeCode,
    string GrantedBy,
    bool IsActive,
    DateTimeOffset GrantedAt);

public sealed record DoctorCertificationDto(
    Guid Id,
    string CertificationType,
    string CertificationNumber,
    string IssuingBody,
    DateTimeOffset ExpiryDate,
    bool IsVerified,
    bool IsExpired);

public sealed record CreateDoctorProfileRequest(
    Guid EmployeeId,
    string DoctorCode,
    string MedicalCouncilRegistrationNumber,
    string LicensingBoard,
    Guid PrimarySpecialtyId,
    decimal OpdFee);

public sealed record UpdateDoctorFeeRequest(
    decimal OpdFee,
    decimal FollowUpFee);
