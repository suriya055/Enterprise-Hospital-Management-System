using Hospital.Domain.EMR.Common;

namespace Hospital.Application.EMR.Models;

public sealed record ClinicalEncounterDto(
    Guid Id,
    string EncounterNumber,
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? AppointmentId,
    EncounterType Type,
    EncounterStatus Status,
    string ChiefComplaint,
    DateTimeOffset StartedAt,
    DateTimeOffset? FinalizedAt,
    DateTimeOffset? SignedAt);

public sealed record EncounterDetailDto(
    Guid Id,
    string EncounterNumber,
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? AppointmentId,
    EncounterType Type,
    EncounterStatus Status,
    string ChiefComplaint,
    string? HistoryOfPresentIllness,
    string SubjectiveNotes,
    string ObjectiveNotes,
    string AssessmentNotes,
    string PlanNotes,
    DateTimeOffset StartedAt,
    DateTimeOffset? FinalizedAt,
    DateTimeOffset? SignedAt,
    Guid? SignedByDoctorId,
    string? DigitalSignatureHash,
    IReadOnlyList<VitalSignDto> Vitals,
    IReadOnlyList<EncounterDiagnosisDto> Diagnoses,
    IReadOnlyList<PrescriptionDto> Prescriptions,
    IReadOnlyList<MedicalOrderDto> MedicalOrders);

public sealed record VitalSignDto(
    Guid Id,
    decimal TemperatureCelsius,
    int SystolicBp,
    int DiastolicBp,
    int HeartRateBpm,
    int RespiratoryRateBpm,
    decimal OxygenSaturationSpo2,
    DateTimeOffset RecordedAt);

public sealed record EncounterDiagnosisDto(
    Guid Id,
    Guid Icd10CodeId,
    string Icd10Code,
    string Description,
    bool IsPrimary,
    DiagnosisType Type,
    DiagnosisCertainty Certainty,
    DateTimeOffset DiagnosedAt);

public sealed record PrescriptionDto(
    Guid Id,
    string MedicationName,
    string Dosage,
    string Frequency,
    int DurationDays,
    string? Instructions,
    DateTimeOffset PrescribedAt,
    bool IsDispensed);

public sealed record MedicalOrderDto(
    Guid Id,
    string OrderType,
    string TestOrProcedureName,
    string? ClinicalNotes,
    OrderStatus Status,
    DateTimeOffset OrderedAt);

public sealed record StartEncounterRequest(
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? AppointmentId = null,
    EncounterType Type = EncounterType.Outpatient,
    string? ChiefComplaint = null);

public sealed record RecordVitalsRequest(
    decimal TemperatureCelsius,
    int SystolicBp,
    int DiastolicBp,
    int HeartRateBpm,
    int RespiratoryRateBpm,
    decimal OxygenSaturationSpo2);

public sealed record UpdateSoapNotesRequest(
    string Subjective,
    string Objective,
    string Assessment,
    string Plan);

public sealed record AddDiagnosisRequest(
    Guid Icd10CodeId,
    string Icd10Code,
    string Description,
    bool IsPrimary = false,
    DiagnosisType Type = DiagnosisType.Final);

public sealed record IssuePrescriptionRequest(
    string MedicationName,
    string Dosage,
    string Frequency,
    int DurationDays,
    string? Instructions = null);

public sealed record AllergyAlertDto(
    Guid PatientId,
    string MedicationName,
    string Allergen,
    string ReactionSeverity,
    bool IsContraindicated);
