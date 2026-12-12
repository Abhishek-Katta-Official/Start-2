using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.DTOs.Responses;
using Matrimony.SharedKernel.Search;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchIndexRebuilder(ISearchCandidateSource candidates, ICandidateSearchDocumentRepository documents, CandidateProjectionBuilder projection, SearchActivityRefresher activity)
{
    public const string JobName = "search.index-rebuild";

    public const int BatchSize = 200;

    public static Task RebuildAllAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<SearchIndexRebuilder>().RebuildAsync(cancellationToken);

    public async Task<SearchIndexRebuildResponse> RebuildAsync(CancellationToken cancellationToken)
    {
        var owners = await candidates.ListOwnerUserIdsAsync(cancellationToken);
        var orphans = (await documents.ListIndexedUserIdsAsync(cancellationToken)).Except(owners).ToList();
        foreach (var batch in owners.Concat(orphans).Chunk(BatchSize))
        {
            await projection.RefreshManyAsync(batch, cancellationToken);
        }
        await activity.RefreshAsync(owners, cancellationToken);
        return new SearchIndexRebuildResponse(owners.Count, orphans.Count);
    }
}
