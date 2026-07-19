namespace Hospital.Domain.EMR.ValueObjects;

public sealed record SOAPNotes(
    string SubjectiveNotes = "",
    string ObjectiveNotes = "",
    string AssessmentNotes = "",
    string PlanNotes = "");

public sealed record VitalSignValues(
    decimal TemperatureCelsius = 37.0m,
    int SystolicBp = 120,
    int DiastolicBp = 80,
    int HeartRateBpm = 72,
    int RespiratoryRateBpm = 16,
    decimal OxygenSaturationSpo2 = 98.0m,
    decimal Bmi = 22.5m);

public sealed record DigitalSignatureInfo(
    string SignatureHash,
    DateTimeOffset SignedAt,
    Guid SignedByDoctorId,
    string HashAlgorithm = "SHA256",
    string CertificateId = "CERT-LOCAL-SYSTEM");
