using System.Security.Cryptography;
using System.Text;
using Hospital.Domain.EMR.Common;
using Hospital.Domain.EMR.ValueObjects;
using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.EMR;

public sealed class ClinicalEncounter : MasterEntity
{
    private readonly List<VitalSign> vitals = [];
    private readonly List<EncounterDiagnosis> diagnoses = [];
    private readonly List<Prescription> prescriptions = [];
    private readonly List<MedicalOrder> medicalOrders = [];
    private readonly List<EncounterAmendment> amendments = [];
    private readonly List<EncounterTimelineEvent> timelineEvents = [];

    private ClinicalEncounter()
    {
        EncounterNumber = string.Empty;
        ChiefComplaint = string.Empty;
        Type = EncounterType.Outpatient;
        Status = EncounterStatus.InProgress;
        SubjectiveNotes = string.Empty;
        ObjectiveNotes = string.Empty;
        AssessmentNotes = string.Empty;
        PlanNotes = string.Empty;
    }

    public ClinicalEncounter(
        string encounterNumber,
        Guid patientId,
        Guid doctorProfileId,
        Guid departmentId,
        Guid? appointmentId = null,
        EncounterType type = EncounterType.Outpatient,
        string? chiefComplaint = null,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), encounterNumber, $"Clinical Encounter {encounterNumber}", "Legal Electronic Medical Record", 0, tenantId)
    {
        EncounterNumber = string.IsNullOrWhiteSpace(encounterNumber) ? throw new ArgumentException("Encounter number cannot be empty.", nameof(encounterNumber)) : encounterNumber.Trim().ToUpperInvariant();
        PatientId = patientId;
        DoctorProfileId = doctorProfileId;
        DepartmentId = departmentId;
        AppointmentId = appointmentId;
        Type = type;
        ChiefComplaint = chiefComplaint?.Trim() ?? "General Outpatient Consultation";
        Status = EncounterStatus.InProgress;
        StartedAt = DateTimeOffset.UtcNow;
        SubjectiveNotes = string.Empty;
        ObjectiveNotes = string.Empty;
        AssessmentNotes = string.Empty;
        PlanNotes = string.Empty;

        AddTimelineEvent("ENCOUNTER_STARTED", $"Started {type} encounter for Patient {patientId} by Doctor {doctorProfileId}.");
    }

    public string EncounterNumber { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorProfileId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public Guid? AppointmentId { get; private set; }

    public EncounterType Type { get; private set; }

    public EncounterStatus Status { get; private set; }

    public string ChiefComplaint { get; private set; }

    public string? HistoryOfPresentIllness { get; private set; }

    public string SubjectiveNotes { get; private set; }

    public string ObjectiveNotes { get; private set; }

    public string AssessmentNotes { get; private set; }

    public string PlanNotes { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset? FinalizedAt { get; private set; }

    public DateTimeOffset? SignedAt { get; private set; }

    public Guid? SignedByDoctorId { get; private set; }

    public string? DigitalSignatureHash { get; private set; }

    public IReadOnlyCollection<VitalSign> Vitals => vitals.AsReadOnly();

    public IReadOnlyCollection<EncounterDiagnosis> Diagnoses => diagnoses.AsReadOnly();

    public IReadOnlyCollection<Prescription> Prescriptions => prescriptions.AsReadOnly();

    public IReadOnlyCollection<MedicalOrder> MedicalOrders => medicalOrders.AsReadOnly();

    public IReadOnlyCollection<EncounterAmendment> Amendments => amendments.AsReadOnly();

    public IReadOnlyCollection<EncounterTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void UpdateSoapNotes(string subjective, string objective, string assessment, string plan)
    {
        if (Status == EncounterStatus.Signed)
        {
            throw new InvalidOperationException("Signed clinical encounters cannot be directly modified. Create an amendment instead.");
        }

        SubjectiveNotes = subjective?.Trim() ?? string.Empty;
        ObjectiveNotes = objective?.Trim() ?? string.Empty;
        AssessmentNotes = assessment?.Trim() ?? string.Empty;
        PlanNotes = plan?.Trim() ?? string.Empty;
        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("SOAP_NOTES_UPDATED", "Updated SOAP clinical notes.");
    }

    public void RecordVitals(decimal temp, int sys, int dia, int hr, int rr, decimal spo2)
    {
        var v = new VitalSign(Id, temp, sys, dia, hr, rr, spo2);
        vitals.Add(v);

        AddTimelineEvent("VITALS_RECORDED", $"Recorded vitals: BP {sys}/{dia}, HR {hr}, Temp {temp}°C, SpO2 {spo2}%.");
    }

    public void AddDiagnosis(Guid icd10CodeId, string icd10Code, string description, bool isPrimary = false, DiagnosisType type = DiagnosisType.Final)
    {
        var diag = new EncounterDiagnosis(Id, icd10CodeId, icd10Code, description, isPrimary, type);
        diagnoses.Add(diag);

        AddTimelineEvent("DIAGNOSIS_ADDED", $"Added {type} diagnosis: [{icd10Code}] {description} (Primary: {isPrimary}).");
    }

    public void IssuePrescription(string medicationName, string dosage, string frequency, int durationDays, string? instructions = null)
    {
        var rx = new Prescription(Id, DoctorProfileId, PatientId, medicationName, dosage, frequency, durationDays, instructions);
        prescriptions.Add(rx);

        AddTimelineEvent("PRESCRIPTION_ISSUED", $"Prescribed {medicationName} {dosage} {frequency} for {durationDays} days.");
    }

    public void RequestMedicalOrder(string orderType, string testOrProcedureName, string? clinicalNotes = null)
    {
        var order = new MedicalOrder(Id, PatientId, DoctorProfileId, orderType, testOrProcedureName, clinicalNotes);
        medicalOrders.Add(order);

        AddTimelineEvent("MEDICAL_ORDER_REQUESTED", $"Placed {orderType} order for {testOrProcedureName}.");
    }

    public void SignEncounter(Guid doctorId)
    {
        EncounterStatusStateMachine.ValidateTransition(Status, EncounterStatus.Signed);

        Status = EncounterStatus.Signed;
        SignedAt = DateTimeOffset.UtcNow;
        FinalizedAt = DateTimeOffset.UtcNow;
        SignedByDoctorId = doctorId;

        string payload = $"{Id}:{EncounterNumber}:{PatientId}:{DoctorProfileId}:{SubjectiveNotes}:{ObjectiveNotes}:{AssessmentNotes}:{PlanNotes}:{SignedAt.Value.Ticks}";
        DigitalSignatureHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
        Version++;

        AddTimelineEvent("ENCOUNTER_SIGNED", $"Digitally signed and sealed encounter. Hash: {DigitalSignatureHash[..16]}...", doctorId.ToString());
    }

    public void AddAmendment(string amendmentReason, string amendedContent, string amendedBy)
    {
        if (Status != EncounterStatus.Signed && Status != EncounterStatus.Amended)
        {
            throw new InvalidOperationException("Amendments can only be added to signed encounters.");
        }

        Status = EncounterStatus.Amended;
        var amend = new EncounterAmendment(Id, amendmentReason, amendedContent, amendedBy);
        amendments.Add(amend);
        UpdatedAt = DateTimeOffset.UtcNow;

        AddTimelineEvent("ENCOUNTER_AMENDED", $"Added clinical amendment by {amendedBy}. Reason: {amendmentReason}", amendedBy);
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new EncounterTimelineEvent(Id, eventCode, description, performedBy));
    }
}
