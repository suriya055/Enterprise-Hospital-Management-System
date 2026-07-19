namespace Hospital.Domain.Pharmacy.ValueObjects;

public sealed record MedicationBatchInfo(
    string BatchNumber,
    string LotNumber,
    DateTimeOffset ExpiryDate,
    string ManufacturerName);

public sealed record DosageInstruction(
    string Dosage,
    string Frequency,
    int DurationDays,
    string? SpecialInstructions);

public sealed record VerificationSummary(
    Guid VerifiedByPharmacistId,
    DateTimeOffset VerifiedAt,
    string? Notes,
    bool IsApproved);
