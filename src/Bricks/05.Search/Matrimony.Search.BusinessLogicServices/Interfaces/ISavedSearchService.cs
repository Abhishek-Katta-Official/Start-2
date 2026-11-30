using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Interfaces;

public interface ISavedSearchService
{
    Task<SavedSearchResponse> CreateAsync(CancellationToken cancellationToken);

    Task<SavedSearchResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<SavedSearchResponse>> ListAsync(CancellationToken cancellationToken);

    Task<SavedSearchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
