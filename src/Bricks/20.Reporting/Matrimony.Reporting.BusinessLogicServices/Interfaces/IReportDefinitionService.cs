using Matrimony.Reporting.DTOs.Responses;

namespace Matrimony.Reporting.BusinessLogicServices.Interfaces;

public interface IReportDefinitionService
{
    Task<ReportDefinitionResponse> CreateAsync(CancellationToken cancellationToken);

    Task<ReportDefinitionResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportDefinitionResponse>> ListAsync(CancellationToken cancellationToken);

    Task<ReportDefinitionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
