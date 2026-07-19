using Hospital.Application.Laboratory.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Laboratory.Common;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Laboratory.Services;

public interface ICriticalLabAlertEngine
{
    Task EvaluateAndTriggerAlertsAsync(Guid labOrderId, Guid patientId, Guid doctorId, IEnumerable<LabTestParameterResultDto> parameters, CancellationToken cancellationToken = default);
}

public interface ILaboratoryService
{
    Task<Result<PagedResult<LabOrderDto>>> SearchLabOrdersAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<LabOrderDetailDto>> GetLabOrderByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<LabOrderDto>> CreateLabOrderAsync(CreateLabOrderRequest request, CancellationToken cancellationToken = default);

    Task<Result<LabSpecimenDto>> CollectSpecimenAsync(Guid labOrderId, CollectSpecimenRequest request, CancellationToken cancellationToken = default);

    Task<Result<LabResultDto>> EnterLabResultsAsync(Guid labOrderId, EnterLabResultsRequest request, CancellationToken cancellationToken = default);

    Task<Result> ApproveLabResultAsync(Guid labOrderId, Guid labResultId, Guid pathologistId, CancellationToken cancellationToken = default);

    Task<Result> AcknowledgeCriticalAlertAsync(Guid alertId, Guid doctorId, CancellationToken cancellationToken = default);
}
