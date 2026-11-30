using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface IAbuseReportService
{
    Task<AbuseReportResponse> CreateAsync(CancellationToken cancellationToken);

    Task<AbuseReportResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<AbuseReportResponse>> ListAsync(CancellationToken cancellationToken);

    Task<AbuseReportStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
