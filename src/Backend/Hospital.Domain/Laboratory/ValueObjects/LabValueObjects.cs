using Hospital.Domain.Laboratory.Common;

namespace Hospital.Domain.Laboratory.ValueObjects;

public sealed record SpecimenBarcode(
    string AccessionNumber,
    string BarcodeHash,
    DateTimeOffset GeneratedAt);

public sealed record TestReferenceRange(
    decimal LowThreshold,
    decimal HighThreshold,
    decimal CriticalLowThreshold,
    decimal CriticalHighThreshold,
    string UnitOfMeasurement);

public sealed record CriticalAlertInfo(
    string ParameterName,
    decimal MeasuredValue,
    AbnormalFlag Flag,
    DateTimeOffset AlertedAt,
    Guid? AcknowledgedByDoctorId = null);
