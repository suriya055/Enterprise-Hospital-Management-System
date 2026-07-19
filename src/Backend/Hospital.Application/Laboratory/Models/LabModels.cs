using Hospital.Domain.Laboratory.Common;

namespace Hospital.Application.Laboratory.Models;

public sealed record LabOrderDto(
    Guid Id,
    string LabOrderNumber,
    Guid PatientId,
    Guid OrderingDoctorId,
    Guid DepartmentId,
    Guid? MedicalOrderId,
    string TestCategoryName,
    LabOrderPriority Priority,
    LabOrderStatus Status,
    DateTimeOffset OrderedAt,
    DateTimeOffset? CompletedAt);

public sealed record LabOrderDetailDto(
    Guid Id,
    string LabOrderNumber,
    Guid PatientId,
    Guid OrderingDoctorId,
    Guid DepartmentId,
    Guid? MedicalOrderId,
    string TestCategoryName,
    LabOrderPriority Priority,
    LabOrderStatus Status,
    string? ClinicalNotes,
    DateTimeOffset OrderedAt,
    DateTimeOffset? CompletedAt,
    IReadOnlyList<LabSpecimenDto> Specimens,
    IReadOnlyList<LabResultDto> Results,
    IReadOnlyList<CriticalLabAlertDto> CriticalAlerts);

public sealed record LabSpecimenDto(
    Guid Id,
    string AccessionNumber,
    string BarcodeHash,
    SpecimenType SpecimenType,
    string CollectionSite,
    Guid CollectedByTechnicianId,
    DateTimeOffset CollectedAt,
    DateTimeOffset? ReceivedInLabAt,
    SpecimenStatus Status);

public sealed record LabResultDto(
    Guid Id,
    string TestName,
    LabResultStatus Status,
    Guid EnteredByTechnicianId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? VerifiedAt,
    Guid? ApprovedByPathologistId,
    DateTimeOffset? ApprovedAt,
    IReadOnlyList<LabTestParameterResultDto> Parameters);

public sealed record LabTestParameterResultDto(
    Guid Id,
    string ParameterName,
    decimal MeasuredValue,
    string UnitOfMeasurement,
    decimal ReferenceLow,
    decimal ReferenceHigh,
    AbnormalFlag Flag);

public sealed record CriticalLabAlertDto(
    Guid Id,
    Guid LabOrderId,
    Guid PatientId,
    Guid DoctorId,
    string ParameterName,
    decimal MeasuredValue,
    AbnormalFlag Flag,
    DateTimeOffset AlertedAt,
    bool IsAcknowledged);

public sealed record CreateLabOrderRequest(
    Guid PatientId,
    Guid OrderingDoctorId,
    Guid DepartmentId,
    string TestCategoryName,
    Guid? MedicalOrderId = null,
    LabOrderPriority Priority = LabOrderPriority.Routine,
    string? ClinicalNotes = null);

public sealed record CollectSpecimenRequest(
    SpecimenType SpecimenType,
    string CollectionSite,
    Guid CollectedByTechnicianId);

public sealed record EnterLabResultsRequest(
    string TestName,
    Guid TechnicianId,
    IReadOnlyList<ParameterValueInput> ParameterValues);

public sealed record ParameterValueInput(
    string ParameterName,
    decimal Value,
    string Unit,
    decimal LowRef,
    decimal HighRef,
    decimal CriticalLowRef,
    decimal CriticalHighRef);
