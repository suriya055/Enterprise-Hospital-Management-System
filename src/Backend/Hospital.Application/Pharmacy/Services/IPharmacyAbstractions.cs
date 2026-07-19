using Hospital.Application.MasterData.Models;
using Hospital.Application.Pharmacy.Models;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Pharmacy.Services;

public interface IPharmacistVerificationEngine
{
    Task<bool> EvaluateMedicationSafetyAsync(Guid patientId, string medicationName, string dosage, CancellationToken cancellationToken = default);
}

public interface IPharmacyService
{
    Task<Result<PagedResult<PharmacyOrderDto>>> SearchPharmacyOrdersAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default);

    Task<Result<PharmacyOrderDetailDto>> GetPharmacyOrderByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<PharmacyOrderDto>> CreatePharmacyOrderAsync(CreatePharmacyOrderRequest request, CancellationToken cancellationToken = default);

    Task<Result> VerifyPrescriptionAsync(Guid pharmacyOrderId, VerifyPrescriptionRequest request, CancellationToken cancellationToken = default);

    Task<Result<DispensingRecordDto>> DispenseMedicationAsync(Guid pharmacyOrderId, DispenseMedicationRequest request, CancellationToken cancellationToken = default);

    Task<Result> RecordHandoverAsync(Guid pharmacyOrderId, RecordHandoverRequest request, CancellationToken cancellationToken = default);
}
