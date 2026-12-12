using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class CandidateExclusionReader(IPrivacyPolicyDecider privacy, IInterestHistoryReader history)
{
    public async Task<CandidateExclusions> ReadAsync(SearchContext context, bool excludesContacted, CancellationToken cancellationToken)
    {
        if (context.MemberUserId is not { } memberUserId) return CandidateExclusions.None;
        var withheld = (await privacy.ListWithheldSubjectsAsync(memberUserId, PrivacyActions.Discover, cancellationToken)).RequireActorAllowed();
        var contacted = await history.ListContactedCounterpartsAsync(memberUserId, cancellationToken);
        return new CandidateExclusions(ContactedExclusionRules.ListExcluded(memberUserId, withheld, contacted, excludesContacted), contacted, excludesContacted);
    }
}
