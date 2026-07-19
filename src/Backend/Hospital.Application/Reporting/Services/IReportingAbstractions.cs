using Hospital.Application.Reporting.Models;
using Hospital.Domain.Reporting.Common;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Reporting.Services;

public interface IAnalyticsQueryEngine
{
    Task<ExecutiveDashboardDto> BuildExecutiveDashboardAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);
}

public interface IReportingService
{
    Task<Result<ExecutiveDashboardDto>> GetExecutiveDashboardAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);

    Task<Result<ClinicalKpiDto>> GetClinicalKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);

    Task<Result<OperationalKpiDto>> GetOperationalKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);

    Task<Result<FinancialKpiDto>> GetFinancialKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);

    Task<Result<SupplyChainKpiDto>> GetSupplyChainKpisAsync(TimePeriod period = TimePeriod.Monthly, CancellationToken cancellationToken = default);
}
