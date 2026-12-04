using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchIndexService(ICandidateSearchDocumentRepository documents, SearchIndexRebuilder rebuilder) : ISearchIndexService
{
    public async Task<SearchIndexHealthResponse> ReadHealthAsync(CancellationToken cancellationToken) =>
        (await documents.CalculateHealthAsync(cancellationToken)).MapToResponse();

    public Task<SearchIndexRebuildResponse> RebuildAsync(CancellationToken cancellationToken) => rebuilder.RebuildAsync(cancellationToken);
}
