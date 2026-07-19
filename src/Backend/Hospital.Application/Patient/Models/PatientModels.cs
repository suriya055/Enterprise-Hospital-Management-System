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
    string? Phone,
    string? Email,
    Guid? PrimaryDoctorId,
    PatientStatus Status);

public sealed record PatientDetailDto(
    Guid Id,
    string Mrn,
    string FirstName,
    string LastName,
    string FullName,
    string Gender,
    DateTimeOffset DateOfBirth,
    string? Phone,
    string? Email,
    string? BloodGroup,
    Guid? PrimaryDoctorId,
    PatientStatus Status,
    bool IsConfidential,
    IReadOnlyList<PatientIdentifierDto> Identifiers,
    IReadOnlyList<PatientRelationshipDto> Relationships,
    IReadOnlyList<PatientConsentDto> Consents);

public sealed record PatientIdentifierDto(
    Guid Id,
    string IdentifierType,
    string IdentifierValue,
    string IssuingAuthority,
    bool IsPrimary);

public sealed record PatientRelationshipDto(
    Guid Id,
    string RelationshipType,
    string RelatedPersonName,
    string? ContactPhone,
    bool IsDependent);

public sealed record PatientConsentDto(
    Guid Id,
    string ConsentType,
    bool IsGranted,
    DateTimeOffset UpdatedAt);

public sealed record RegisterPatientRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    string Gender,
    DateTimeOffset DateOfBirth,
    string? Phone,
    string? Email,
    Guid? PrimaryDoctorId);

public sealed record MergePatientRequest(
    Guid PrimaryPatientId,
    Guid TargetPatientId,
    string ApprovedBy,
    string Reason);

public sealed record DuplicateMatchResult(
    Guid CandidatePatientId,
    string CandidateMrn,
    string CandidateFullName,
    double MatchScorePercentage,
    string MatchReason);
