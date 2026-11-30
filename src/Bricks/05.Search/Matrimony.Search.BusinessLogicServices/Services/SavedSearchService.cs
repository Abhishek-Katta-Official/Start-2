using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.DTOs.Responses;
using Matrimony.Search.Models.ValueObjects;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SavedSearchService(ISavedSearchRepository repository) : ISavedSearchService
{
    public async Task<SavedSearchResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = SavedSearch.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<SavedSearchResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<SavedSearchResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<SavedSearchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new SavedSearchStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == SavedSearchStatus.Active),
            entities.Count(entity => entity.Status == SavedSearchStatus.Archived));
        return statistics.MapToResponse();
    }
}
