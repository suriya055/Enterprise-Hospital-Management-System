using Hospital.Domain.Patient.Common;

namespace Hospital.Application.Patient.Models;

public sealed record PatientDto(
    Guid Id,
    string Mrn,
    string FirstName,
    string LastName,
    string FullName,
    string Gender,
    DateTimeOffset DateOfBirth,
    string? NationalId,
    string? Phone,
    string? Email,
    string? StreetAddress,
    string? City,
    string? PostalCode,
    Guid? PrimaryDoctorId,
    PatientStatus Status,
    bool IsConfidential);

public sealed record EmergencyContactDto(
    Guid Id,
    string Name,
    string Relationship,
    string Phone,
    string? Address,
    int Priority,
    bool IsNextOfKin);

public sealed record PatientInsuranceDto(
    Guid Id,
    string ProviderName,
    string PolicyNumber,
    string? GroupNumber,
    decimal CoveragePercentage,
    DateTimeOffset StartDate,
    DateTimeOffset? EndDate,
    bool IsPrimary,
    string Status);

public sealed record PatientClinicalProfileDto(
    Guid Id,
    string BloodGroup,
    string Allergies,
    string MedicalAlerts,
    string ChronicConditions,
    string HighRiskFlags,
    string LastUpdatedBy,
    DateTimeOffset UpdatedAt);

public sealed record PatientConsentDto(
    Guid Id,
    string ConsentType,
    bool IsGranted,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<PatientConsentVersionDto> Versions);

public sealed record PatientConsentVersionDto(
    Guid Id,
    int VersionNumber,
    bool IsGranted,
    string UpdatedBy,
    string? Notes,
    DateTimeOffset EffectiveFrom,
    DateTimeOffset? ExpirationDate,
    string? RevokedBy,
    DateTimeOffset? RevokedAt);

public sealed record PatientTimelineEventDto(
    Guid Id,
    PatientTimelineCategory Category,
    string EventCode,
    string Description,
    string PerformedBy,
    string? CorrelationId,
    string? Workstation,
    string? Module,
    DateTimeOffset OccurredAt);

public sealed record PatientDetailDto(
    Guid Id,
    string Mrn,
    string FirstName,
    string LastName,
    string FullName,
    string Gender,
    DateTimeOffset DateOfBirth,
    string? NationalId,
    string? Phone,
    string? Email,
    string? StreetAddress,
    string? City,
    string? PostalCode,
    Guid? PrimaryDoctorId,
    Guid? OriginalFacilityId,
    PatientStatus Status,
    bool IsConfidential,
    PatientClinicalProfileDto? ClinicalProfile,
    IReadOnlyList<EmergencyContactDto> EmergencyContacts,
    IReadOnlyList<PatientInsuranceDto> InsurancePolicies,
    IReadOnlyList<PatientConsentDto> Consents,
    IReadOnlyList<PatientTimelineEventDto> TimelineEvents);

public sealed record CheckDuplicateRequest(
    string FirstName,
    string LastName,
    DateTimeOffset DateOfBirth,
    string? NationalId,
    string? Phone);

public sealed record DuplicateMatchResult(
    Guid CandidatePatientId,
    string CandidateMrn,
    string CandidateFullName,
    DateTimeOffset DateOfBirth,
    string? Phone,
    string? NationalId,
    IdentityConfidenceLevel ConfidenceLevel,
    string MatchReason);

public sealed record RegisterPatientRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    string Gender,
    DateTimeOffset DateOfBirth,
    string? NationalId,
    string? Phone,
    string? Email,
    string? StreetAddress,
    string? City,
    string? PostalCode,
    string? BloodGroup,
    string? Allergies,
    string? MedicalAlerts,
    string? ChronicConditions,
    string? HighRiskFlags,
    List<EmergencyContactDto>? EmergencyContacts,
    List<PatientInsuranceDto>? InsurancePolicies,
    bool IsConfidential,
    Guid? PrimaryDoctorId,
    Guid? FacilityId);

public sealed record UpdatePatientRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    string Gender,
    DateTimeOffset DateOfBirth,
    string? Phone,
    string? Email,
    string? StreetAddress,
    string? City,
    string? PostalCode,
    bool IsConfidential,
    string Reason);

public sealed record MergePatientRequest(
    Guid PrimaryPatientId,
    Guid TargetPatientId,
    string ApprovedBy,
    string Reason);
