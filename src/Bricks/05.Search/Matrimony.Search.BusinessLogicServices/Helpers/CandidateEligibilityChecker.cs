using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Search;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class CandidateEligibilityChecker(ISearchCandidateSource candidates, IMemberStatusReader statuses, CandidateProjectionBuilder projection)
{
    public async Task<IReadOnlyList<CandidateSearchDocument>> KeepEligibleAsync(SearchContext context, IReadOnlyList<CandidateSearchDocument> documents, CancellationToken cancellationToken) =>
        !context.IsMemberContext || documents.Count == 0 ? documents : await FilterAsync(documents, cancellationToken);

    private async Task<IReadOnlyList<CandidateSearchDocument>> FilterAsync(IReadOnlyList<CandidateSearchDocument> documents, CancellationToken cancellationToken)
    {
        var candidateIds = documents.Select(document => document.CandidateUserId).ToList();
        var published = (await candidates.ListPublishedAmongAsync(candidateIds, cancellationToken)).ToHashSet();
        var memberStatuses = await statuses.ListStatusesAsync(candidateIds, cancellationToken);
        var eligible = documents.Where(document => published.Contains(document.CandidateUserId) && !CandidateDiscoverability.IsMemberHidden(memberStatuses.GetValueOrDefault(document.CandidateUserId))).ToList();
        await projection.RefreshManyAsync(candidateIds.Except(eligible.Select(document => document.CandidateUserId)).ToList(), cancellationToken);
        return eligible;
    }
}
