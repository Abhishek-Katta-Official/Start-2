using Matrimony.Reporting.BusinessLogicServices.Interfaces;
using Matrimony.Reporting.BusinessLogicServices.Mappers;
using Matrimony.Reporting.Domain.Entities;
using Matrimony.Reporting.Domain.Enums;
using Matrimony.Reporting.Domain.Repositories;
using Matrimony.Reporting.DTOs.Responses;
using Matrimony.Reporting.Models.ValueObjects;

namespace Matrimony.Reporting.BusinessLogicServices.Services;

public sealed class ReportDefinitionService(IReportDefinitionRepository repository) : IReportDefinitionService
{
    public async Task<ReportDefinitionResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = ReportDefinition.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<ReportDefinitionResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<ReportDefinitionResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<ReportDefinitionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new ReportDefinitionStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == ReportDefinitionStatus.Active),
            entities.Count(entity => entity.Status == ReportDefinitionStatus.Archived));
        return statistics.MapToResponse();
    }
}
