using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class CandidateFinder(ICandidateSearchDocumentRepository documents, IPrivacyPolicyDecider privacy, MatchScoreEnricher scores, SearchClock clock)
{
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    public async Task<CandidateResults> FindAsync(SearchRun run, SearchPlan plan, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);
        try
        {
            return await FindWithinAsync(run, await BuildQueryAsync(run.Context, plan, run.Sort, timeout.Token), timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw SearchErrors.Timeout();
        }
    }

    public async Task<CandidateQuery> BuildQueryAsync(SearchContext context, SearchPlan plan, SearchSort sort, CancellationToken cancellationToken) =>
        new(
            SearchPlanRules.Pair(plan.Filters),
            await ListExcludedAsync(context, cancellationToken),
            context.IsMemberContext,
            context.IsMemberContext ? null : context.Scope,
            clock.Today,
            sort == SearchSort.Compatibility ? SearchSort.RecentlyUpdated : sort);

    private async Task<IReadOnlyList<Guid>> ListExcludedAsync(SearchContext context, CancellationToken cancellationToken) =>
        context.MemberUserId is { } memberUserId ? [memberUserId, .. (await privacy.ListWithheldSubjectsAsync(memberUserId, PrivacyActions.Discover, cancellationToken)).RequireActorAllowed()] : [];

    private async Task<CandidateResults> FindWithinAsync(SearchRun run, CandidateQuery query, CancellationToken cancellationToken) =>
        run.Sort == SearchSort.Compatibility && run.Context.MemberUserId is { } memberUserId
            ? await FindByCompatibilityAsync(memberUserId, query, run.Paging, cancellationToken) ?? (await FindPageAsync(run.Context, query, run.Paging, cancellationToken) with { IsCompatibilityAvailable = false })
            : await FindPageAsync(run.Context, query, run.Paging, cancellationToken);

    private async Task<CandidateResults> FindPageAsync(SearchContext context, CandidateQuery query, SearchPaging paging, CancellationToken cancellationToken)
    {
        var page = await documents.SearchAsync(query, paging, cancellationToken);
        var scored = context.MemberUserId is { } memberUserId ? await scores.ScoreAsync(memberUserId, page.Items.Select(document => document.CandidateUserId).ToList(), cancellationToken) : null;
        return new CandidateResults(page.Items, page.TotalCount, scored ?? new Dictionary<Guid, MatchScore>(), scored is not null);
    }

    private async Task<CandidateResults?> FindByCompatibilityAsync(Guid memberUserId, CandidateQuery query, SearchPaging paging, CancellationToken cancellationToken)
    {
        var candidateIds = await documents.ListMatchingIdsAsync(query, SearchPagingRules.CompatibilityWindow, cancellationToken);
        var scored = await scores.ScoreAsync(memberUserId, candidateIds, cancellationToken);
        if (scored is null) return null;
        var items = await documents.ListByUserIdsAsync(CompatibilityRanking.SelectPage(candidateIds, scored, paging), cancellationToken);
        return new CandidateResults(CompatibilityRanking.Order(items, scored), candidateIds.Count, scored, true);
    }
}
