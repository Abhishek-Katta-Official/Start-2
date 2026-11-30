using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.PrivacySafety.Models.ValueObjects;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class AbuseReportService(IAbuseReportRepository repository) : IAbuseReportService
{
    public async Task<AbuseReportResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = AbuseReport.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<AbuseReportResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<AbuseReportResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<AbuseReportStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new AbuseReportStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == AbuseReportStatus.Active),
            entities.Count(entity => entity.Status == AbuseReportStatus.Archived));
        return statistics.MapToResponse();
    }
}
