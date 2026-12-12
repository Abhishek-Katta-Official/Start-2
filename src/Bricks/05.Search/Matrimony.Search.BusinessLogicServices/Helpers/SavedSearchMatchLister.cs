using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SavedSearchMatchLister(SearchContextResolver contexts, SearchFieldResolver fieldResolver, SearchPlanner planner, CandidateFinder finder, ICandidateSearchDocumentRepository documents)
{
    public async Task<IReadOnlyList<Guid>> ListAsync(SavedSearch savedSearch, CancellationToken cancellationToken)
    {
        var context = await contexts.ResolveSystemAsync(savedSearch.OwnerUserId, cancellationToken);
        var run = new SearchRun(context, savedSearch.Mode, savedSearch.Filters, savedSearch.Sort, SearchPagingRules.Normalize(1, null), Domain.Enums.SearchSource.Alert, savedSearch.Id, ContactedExclusionRules.Resolve(context, savedSearch.ExcludeContacted));
        var plan = await planner.PlanAsync(run, await fieldResolver.ReadForContextAsync(context, cancellationToken), cancellationToken);
        var query = await finder.BuildQueryAsync(context, plan, Domain.Enums.SearchSort.RecentlyJoined, run.ExcludesContacted, cancellationToken);
        return await documents.ListMatchingIdsAsync(query, SavedSearchRules.MaximumKnownCandidates, cancellationToken);
    }
}
