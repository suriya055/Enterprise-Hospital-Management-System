using Hospital.Domain.MasterData.Common;
using Hospital.Domain.Pharmacy.Common;

namespace Hospital.Domain.Pharmacy;

public sealed class PharmacyOrder : MasterEntity
{
    private readonly List<DispensingRecord> dispensingRecords = [];
    private readonly List<PharmacyTimelineEvent> timelineEvents = [];

    private PharmacyOrder()
    {
        PharmacyOrderNumber = string.Empty;
        MedicationName = string.Empty;
        Dosage = string.Empty;
        Frequency = string.Empty;
        Priority = PharmacyOrderPriority.Routine;
        Status = PharmacyOrderStatus.Received;
    }

    public PharmacyOrder(
        string pharmacyOrderNumber,
        Guid patientId,
        Guid doctorProfileId,
        Guid departmentId,
        string medicationName,
        string dosage,
        string frequency,
        int durationDays,
        Guid? prescriptionId = null,
        PharmacyOrderPriority priority = PharmacyOrderPriority.Routine,
        string? specialInstructions = null,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), pharmacyOrderNumber, $"Pharmacy Order {pharmacyOrderNumber}", "Medication Fulfillment Execution Aggregate", 0, tenantId)
    {
        PharmacyOrderNumber = string.IsNullOrWhiteSpace(pharmacyOrderNumber) ? throw new ArgumentException("Pharmacy order number cannot be empty.", nameof(pharmacyOrderNumber)) : pharmacyOrderNumber.Trim().ToUpperInvariant();
        PatientId = patientId;
        DoctorProfileId = doctorProfileId;
        DepartmentId = departmentId;
        MedicationName = medicationName?.Trim() ?? string.Empty;
        Dosage = dosage?.Trim() ?? string.Empty;
        Frequency = frequency?.Trim() ?? string.Empty;
        DurationDays = durationDays;
        PrescriptionId = prescriptionId;
        Priority = priority;
        SpecialInstructions = specialInstructions?.Trim();
        Status = PharmacyOrderStatus.Received;
        OrderedAt = DateTimeOffset.UtcNow;

        AddTimelineEvent("PHARMACY_ORDER_RECEIVED", $"Received {priority} order for {medicationName} {dosage} for Patient {patientId}.");
    }

    public string PharmacyOrderNumber { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public Guid? PrescriptionId { get; private set; }

    public string MedicationName { get; private set; }

    public string Dosage { get; private set; }

    public string Frequency { get; private set; }

    public int DurationDays { get; private set; }

    public PharmacyOrderPriority Priority { get; private set; }

    public PharmacyOrderStatus Status { get; private set; }

    public string? SpecialInstructions { get; private set; }

    public DateTimeOffset OrderedAt { get; private set; }

    public PharmacistVerification? Verification { get; private set; }

    public PatientHandoverRecord? Handover { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    public IReadOnlyCollection<DispensingRecord> DispensingRecords => dispensingRecords.AsReadOnly();

    public IReadOnlyCollection<PharmacyTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void VerifyByPharmacist(Guid pharmacistId, string? notes = null)
    {
        PharmacyOrderStatusStateMachine.ValidateTransition(Status, PharmacyOrderStatus.PharmacistVerified);

        Verification = new PharmacistVerification(Id, pharmacistId, notes);
        Status = PharmacyOrderStatus.PharmacistVerified;
        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("PRESCRIPTION_VERIFIED", $"Pharmacist {pharmacistId} clinically verified medication safety.", pharmacistId.ToString());
    }

    public DispensingRecord RecordDispensing(
        string substitutedDrugName,
        string batchNumber,
        string lotNumber,
        DateTimeOffset expiryDate,
        int quantityDispensed,
        Guid pharmacistId)
    {
        PharmacyOrderStatusStateMachine.ValidateTransition(Status, PharmacyOrderStatus.Dispensed);

        var record = new DispensingRecord(Id, MedicationName, substitutedDrugName, batchNumber, lotNumber, expiryDate, quantityDispensed, pharmacistId);
        dispensingRecords.Add(record);

        Status = PharmacyOrderStatus.Dispensed;
        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("MEDICATION_DISPENSED", $"Dispensed {quantityDispensed} units of {record.DispensedMedicationName} (Batch: {batchNumber}, Expiry: {expiryDate:yyyy-MM-dd}).", pharmacistId.ToString());
        return record;
    }

    public void RecordPatientHandover(string recipientName, string? counselingNotes, Guid pharmacistId)
    {
        PharmacyOrderStatusStateMachine.ValidateTransition(Status, PharmacyOrderStatus.HandedToPatient);

        Handover = new PatientHandoverRecord(Id, recipientName, counselingNotes, pharmacistId);
        Status = PharmacyOrderStatus.HandedToPatient;
        CompletedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("PATIENT_HANDOVER_COMPLETED", $"Handed over medication to {recipientName}. Counseling completed.", pharmacistId.ToString());
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new PharmacyTimelineEvent(Id, eventCode, description, performedBy));
    }
}
