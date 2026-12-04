using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Interfaces;

public interface ISearchHistoryService
{
    Task<IReadOnlyList<SearchHistoryResponse>> ListAsync(SearchTarget target, CancellationToken cancellationToken);

    Task<SearchHistoryResponse> FindAsync(SearchTarget target, Guid executionId, CancellationToken cancellationToken);

    Task DeleteAsync(SearchTarget target, Guid executionId, CancellationToken cancellationToken);

    Task<int> ClearAsync(SearchTarget target, CancellationToken cancellationToken);
}
