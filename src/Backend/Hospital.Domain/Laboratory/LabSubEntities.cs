using Hospital.Domain.Laboratory.Common;

namespace Hospital.Domain.Laboratory;

public sealed class LabSpecimen
{
    private LabSpecimen()
    {
        AccessionNumber = string.Empty;
        BarcodeHash = string.Empty;
        CollectionSite = string.Empty;
        Status = SpecimenStatus.PendingCollection;
    }

    public LabSpecimen(
        Guid labOrderId,
        string accessionNumber,
        string barcodeHash,
        SpecimenType specimenType,
        string collectionSite,
        Guid collectedByTechnicianId)
    {
        Id = Guid.NewGuid();
        LabOrderId = labOrderId;
        AccessionNumber = accessionNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        BarcodeHash = barcodeHash;
        SpecimenType = specimenType;
        CollectionSite = collectionSite?.Trim() ?? "Right Arm Venipuncture";
        CollectedByTechnicianId = collectedByTechnicianId;
        CollectedAt = DateTimeOffset.UtcNow;
        Status = SpecimenStatus.Collected;
    }

    public Guid Id { get; private set; }

    public Guid LabOrderId { get; private set; }

    public string AccessionNumber { get; private set; }

    public string BarcodeHash { get; private set; }

    public SpecimenType SpecimenType { get; private set; }

    public string CollectionSite { get; private set; }

    public Guid CollectedByTechnicianId { get; private set; }

    public DateTimeOffset CollectedAt { get; private set; }

    public DateTimeOffset? ReceivedInLabAt { get; private set; }

    public SpecimenStatus Status { get; private set; }

    public void MarkReceivedInLab()
    {
        Status = SpecimenStatus.ReceivedInLab;
        ReceivedInLabAt = DateTimeOffset.UtcNow;
    }
}

public sealed class LabResult
{
    private readonly List<LabTestParameterResult> parameters = [];

    private LabResult()
    {
        TestName = string.Empty;
        Status = LabResultStatus.Pending;
    }

    public LabResult(Guid labOrderId, string testName, Guid enteredByTechnicianId)
    {
        Id = Guid.NewGuid();
        LabOrderId = labOrderId;
        TestName = testName?.Trim() ?? "General Test";
        EnteredByTechnicianId = enteredByTechnicianId;
        Status = LabResultStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid LabOrderId { get; private set; }

    public string TestName { get; private set; }

    public LabResultStatus Status { get; private set; }

    public Guid EnteredByTechnicianId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? VerifiedAt { get; private set; }

    public Guid? ApprovedByPathologistId { get; private set; }

    public DateTimeOffset? ApprovedAt { get; private set; }

    public IReadOnlyCollection<LabTestParameterResult> Parameters => parameters.AsReadOnly();

    public void AddParameterValue(
        string parameterName,
        decimal value,
        string unit,
        decimal lowRef,
        decimal highRef,
        decimal criticalLowRef,
        decimal criticalHighRef)
    {
        var p = new LabTestParameterResult(Id, parameterName, value, unit, lowRef, highRef, criticalLowRef, criticalHighRef);
        parameters.Add(p);
        Status = LabResultStatus.Entered;
    }

    public void VerifyByTechnician()
    {
        LabResultStatusStateMachine.ValidateTransition(Status, LabResultStatus.VerifiedByTechnician);
        Status = LabResultStatus.VerifiedByTechnician;
        VerifiedAt = DateTimeOffset.UtcNow;
    }

    public void ApproveByPathologist(Guid pathologistId)
    {
        LabResultStatusStateMachine.ValidateTransition(Status, LabResultStatus.ApprovedByPathologist);
        Status = LabResultStatus.ApprovedByPathologist;
        ApprovedByPathologistId = pathologistId;
        ApprovedAt = DateTimeOffset.UtcNow;
    }

    public void PublishReport()
    {
        LabResultStatusStateMachine.ValidateTransition(Status, LabResultStatus.Published);
        Status = LabResultStatus.Published;
    }
}

public sealed class LabTestParameterResult
{
    private LabTestParameterResult()
    {
        ParameterName = string.Empty;
        UnitOfMeasurement = string.Empty;
        Flag = AbnormalFlag.Normal;
    }

    public LabTestParameterResult(
        Guid labResultId,
        string parameterName,
        decimal measuredValue,
        string unitOfMeasurement,
        decimal referenceLow,
        decimal referenceHigh,
        decimal criticalLow,
        decimal criticalHigh)
    {
        Id = Guid.NewGuid();
        LabResultId = labResultId;
        ParameterName = parameterName?.Trim() ?? string.Empty;
        MeasuredValue = measuredValue;
        UnitOfMeasurement = unitOfMeasurement?.Trim() ?? string.Empty;
        ReferenceLow = referenceLow;
        ReferenceHigh = referenceHigh;
        CriticalLow = criticalLow;
        CriticalHigh = criticalHigh;

        if (measuredValue <= criticalLow)
        {
            Flag = AbnormalFlag.CriticalLow;
        }
        else if (measuredValue >= criticalHigh)
        {
            Flag = AbnormalFlag.CriticalHigh;
        }
        else if (measuredValue < referenceLow || measuredValue > referenceHigh)
        {
            Flag = AbnormalFlag.Abnormal;
        }
        else
        {
            Flag = AbnormalFlag.Normal;
        }
    }

    public Guid Id { get; private set; }

    public Guid LabResultId { get; private set; }

    public string ParameterName { get; private set; }

    public decimal MeasuredValue { get; private set; }

    public string UnitOfMeasurement { get; private set; }

    public decimal ReferenceLow { get; private set; }

    public decimal ReferenceHigh { get; private set; }

    public decimal CriticalLow { get; private set; }

    public decimal CriticalHigh { get; private set; }

    public AbnormalFlag Flag { get; private set; }
}

public sealed class CriticalLabAlert
{
    private CriticalLabAlert()
    {
        ParameterName = string.Empty;
        Flag = AbnormalFlag.CriticalHigh;
    }

    public CriticalLabAlert(
        Guid labOrderId,
        Guid patientId,
        Guid doctorId,
        string parameterName,
        decimal measuredValue,
        AbnormalFlag flag)
    {
        Id = Guid.NewGuid();
        LabOrderId = labOrderId;
        PatientId = patientId;
        DoctorId = doctorId;
        ParameterName = parameterName?.Trim() ?? string.Empty;
        MeasuredValue = measuredValue;
        Flag = flag;
        AlertedAt = DateTimeOffset.UtcNow;
        IsAcknowledged = false;
    }

    public Guid Id { get; private set; }

    public Guid LabOrderId { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorId { get; private set; }

    public string ParameterName { get; private set; }

    public decimal MeasuredValue { get; private set; }

    public AbnormalFlag Flag { get; private set; }

    public DateTimeOffset AlertedAt { get; private set; }

    public bool IsAcknowledged { get; private set; }

    public DateTimeOffset? AcknowledgedAt { get; private set; }

    public void Acknowledge()
    {
        IsAcknowledged = true;
        AcknowledgedAt = DateTimeOffset.UtcNow;
    }
}

public sealed class LabTimelineEvent
{
    private LabTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public LabTimelineEvent(Guid labOrderId, string eventCode, string description, string? performedBy = null)
    {
        Id = Guid.NewGuid();
        LabOrderId = labOrderId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid LabOrderId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditLabChange
{
    private AuditLabChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditLabChange(
        string entityType,
        Guid entityId,
        string fieldName,
        string? oldValue,
        string? newValue,
        string changedBy,
        string? reason = null,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType?.Trim() ?? "LabOrder";
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? string.Empty;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedBy = changedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        TenantId = tenantId;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public string FieldName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; }

    public string? Reason { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}

public sealed class LabOutboxMessage
{
    private LabOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public LabOutboxMessage(string eventType, string payloadJson, Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "LAB_EVENT";
        PayloadJson = payloadJson;
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EventType { get; private set; }

    public string PayloadJson { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
