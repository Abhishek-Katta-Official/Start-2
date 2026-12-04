using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Interfaces;

public interface ISavedSearchService
{
    Task<IReadOnlyList<SavedSearchResponse>> ListAsync(SearchTarget target, CancellationToken cancellationToken);

    Task<SavedSearchResponse> FindAsync(SearchTarget target, Guid savedSearchId, CancellationToken cancellationToken);

    Task<SavedSearchResponse> CreateAsync(SearchTarget target, SavedSearchRequest request, CancellationToken cancellationToken);

    Task<SavedSearchResponse> UpdateAsync(SearchTarget target, Guid savedSearchId, SavedSearchRequest request, CancellationToken cancellationToken);

    Task<SavedSearchResponse> PauseAsync(SearchTarget target, Guid savedSearchId, CancellationToken cancellationToken);

    Task<SavedSearchResponse> ResumeAsync(SearchTarget target, Guid savedSearchId, CancellationToken cancellationToken);

    Task<SavedSearchResponse> ArchiveAsync(SearchTarget target, Guid savedSearchId, CancellationToken cancellationToken);

    Task<SearchResultResponse> ExecuteAsync(SearchTarget target, Guid savedSearchId, SearchPageRequest? page, CancellationToken cancellationToken);

    Task<SavedSearchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
