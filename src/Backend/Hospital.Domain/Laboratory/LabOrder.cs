using System.Security.Cryptography;
using System.Text;
using Hospital.Domain.Laboratory.Common;
using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.Laboratory;

public sealed class LabOrder : MasterEntity
{
    private readonly List<LabSpecimen> specimens = [];
    private readonly List<LabResult> results = [];
    private readonly List<CriticalLabAlert> criticalAlerts = [];
    private readonly List<LabTimelineEvent> timelineEvents = [];

    private LabOrder()
    {
        LabOrderNumber = string.Empty;
        TestCategoryName = string.Empty;
        Priority = LabOrderPriority.Routine;
        Status = LabOrderStatus.Requested;
    }

    public LabOrder(
        string labOrderNumber,
        Guid patientId,
        Guid orderingDoctorId,
        Guid departmentId,
        string testCategoryName,
        Guid? medicalOrderId = null,
        LabOrderPriority priority = LabOrderPriority.Routine,
        string? clinicalNotes = null,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), labOrderNumber, $"Lab Order {labOrderNumber}", "Laboratory Test Order Execution Aggregate", 0, tenantId)
    {
        LabOrderNumber = string.IsNullOrWhiteSpace(labOrderNumber) ? throw new ArgumentException("Lab order number cannot be empty.", nameof(labOrderNumber)) : labOrderNumber.Trim().ToUpperInvariant();
        PatientId = patientId;
        OrderingDoctorId = orderingDoctorId;
        DepartmentId = departmentId;
        TestCategoryName = testCategoryName?.Trim() ?? "General Diagnostic Panel";
        MedicalOrderId = medicalOrderId;
        Priority = priority;
        ClinicalNotes = clinicalNotes?.Trim();
        Status = LabOrderStatus.Requested;
        OrderedAt = DateTimeOffset.UtcNow;

        AddTimelineEvent("LAB_ORDER_REQUESTED", $"Requested {priority} {testCategoryName} for Patient {patientId} by Doctor {orderingDoctorId}.");
    }

    public string LabOrderNumber { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid OrderingDoctorId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public Guid? MedicalOrderId { get; private set; }

    public string TestCategoryName { get; private set; }

    public LabOrderPriority Priority { get; private set; }

    public LabOrderStatus Status { get; private set; }

    public string? ClinicalNotes { get; private set; }

    public DateTimeOffset OrderedAt { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    public IReadOnlyCollection<LabSpecimen> Specimens => specimens.AsReadOnly();

    public IReadOnlyCollection<LabResult> Results => results.AsReadOnly();

    public IReadOnlyCollection<CriticalLabAlert> CriticalAlerts => criticalAlerts.AsReadOnly();

    public IReadOnlyCollection<LabTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public LabSpecimen CollectSpecimen(SpecimenType specimenType, string collectionSite, Guid collectedByTechnicianId)
    {
        string accessionNumber = $"ACC-{DateTimeOffset.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        string barcodeHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{accessionNumber}:{Id}:{specimenType}:{DateTimeOffset.UtcNow.Ticks}")));

        var spec = new LabSpecimen(Id, accessionNumber, barcodeHash, specimenType, collectionSite, collectedByTechnicianId);
        specimens.Add(spec);

        Status = LabOrderStatus.SpecimenCollected;
        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("SPECIMEN_COLLECTED", $"Collected {specimenType} specimen. Accession Barcode: {accessionNumber}.", collectedByTechnicianId.ToString());
        return spec;
    }

    public LabResult CreateResultRecord(string testName, Guid technicianId)
    {
        var res = new LabResult(Id, testName, technicianId);
        results.Add(res);

        Status = LabOrderStatus.InTesting;
        AddTimelineEvent("RESULT_RECORD_CREATED", $"Created result record for {testName}.", technicianId.ToString());
        return res;
    }

    public void TriggerCriticalAlert(string parameterName, decimal measuredValue, AbnormalFlag flag, Guid doctorId)
    {
        var alert = new CriticalLabAlert(Id, PatientId, doctorId, parameterName, measuredValue, flag);
        criticalAlerts.Add(alert);

        AddTimelineEvent("CRITICAL_ALERT_TRIGGERED", $"CRITICAL ALERT: {parameterName} value {measuredValue} ({flag})!", doctorId.ToString());
    }

    public void CompleteOrder()
    {
        Status = LabOrderStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
        Version++;

        AddTimelineEvent("LAB_ORDER_COMPLETED", $"Completed all lab results and published verified report for order {LabOrderNumber}.");
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new LabTimelineEvent(Id, eventCode, description, performedBy));
    }
}
