using Hospital.Domain.Pharmacy.Common;

namespace Hospital.Application.Pharmacy.Models;

public sealed record PharmacyOrderDto(
    Guid Id,
    string PharmacyOrderNumber,
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? PrescriptionId,
    string MedicationName,
    string Dosage,
    string Frequency,
    int DurationDays,
    PharmacyOrderPriority Priority,
    PharmacyOrderStatus Status,
    DateTimeOffset OrderedAt,
    DateTimeOffset? CompletedAt);

public sealed record PharmacyOrderDetailDto(
    Guid Id,
    string PharmacyOrderNumber,
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    Guid? PrescriptionId,
    string MedicationName,
    string Dosage,
    string Frequency,
    int DurationDays,
    PharmacyOrderPriority Priority,
    PharmacyOrderStatus Status,
    string? SpecialInstructions,
    DateTimeOffset OrderedAt,
    DateTimeOffset? CompletedAt,
    PharmacistVerificationDto? Verification,
    IReadOnlyList<DispensingRecordDto> DispensingRecords,
    PatientHandoverRecordDto? Handover);

public sealed record PharmacistVerificationDto(
    Guid Id,
    Guid PharmacistId,
    string Notes,
    VerificationStatus Status,
    DateTimeOffset VerifiedAt);

public sealed record DispensingRecordDto(
    Guid Id,
    string OriginalMedicationName,
    string? SubstitutedDrugName,
    string DispensedMedicationName,
    string BatchNumber,
    string LotNumber,
    DateTimeOffset ExpiryDate,
    int QuantityDispensed,
    Guid PharmacistId,
    DateTimeOffset DispensedAt);

public sealed record PatientHandoverRecordDto(
    Guid Id,
    string RecipientName,
    string? CounselingNotes,
    Guid PharmacistId,
    DateTimeOffset HandedOverAt);

public sealed record CreatePharmacyOrderRequest(
    Guid PatientId,
    Guid DoctorProfileId,
    Guid DepartmentId,
    string MedicationName,
    string Dosage,
    string Frequency,
    int DurationDays,
    Guid? PrescriptionId = null,
    PharmacyOrderPriority Priority = PharmacyOrderPriority.Routine,
    string? SpecialInstructions = null);

public sealed record VerifyPrescriptionRequest(
    Guid PharmacistId,
    string? Notes = null);

public sealed record DispenseMedicationRequest(
    string? SubstitutedDrugName,
    string BatchNumber,
    string LotNumber,
    DateTimeOffset ExpiryDate,
    int QuantityDispensed,
    Guid PharmacistId);

public sealed record RecordHandoverRequest(
    string RecipientName,
    string? CounselingNotes,
    Guid PharmacistId);
