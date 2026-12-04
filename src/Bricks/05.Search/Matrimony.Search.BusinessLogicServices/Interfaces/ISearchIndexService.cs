using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Interfaces;

public interface ISearchIndexService
{
    Task<SearchIndexHealthResponse> ReadHealthAsync(CancellationToken cancellationToken);

    Task<SearchIndexRebuildResponse> RebuildAsync(CancellationToken cancellationToken);
}
