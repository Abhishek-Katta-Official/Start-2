using Matrimony.Matching.Domain.Entities;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed class MatchPrivacyGuard(IPrivacyPolicyDecider decider)
{
    public Task<PrivacyWithheldSubjects> ListWithheldAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        decider.ListWithheldSubjectsAsync(memberUserId, PrivacyActions.ViewProfile, cancellationToken);

    public async Task<IReadOnlyList<MatchRecommendation>> KeepVisibleAsync(Guid memberUserId, IReadOnlyList<MatchRecommendation> recommendations, CancellationToken cancellationToken)
    {
        var withheld = await ListWithheldAsync(memberUserId, cancellationToken);
        return withheld.IsActorRestricted ? [] : recommendations.Where(recommendation => !withheld.UserIds.Contains(recommendation.CandidateUserId)).ToList();
    }

    public async Task<MatchOverride> RequireAllowedAsync(MatchOverride matchOverride, CancellationToken cancellationToken) =>
        !matchOverride.IsInclusion || await decider.IsAllowedAsync(matchOverride.MemberUserId, matchOverride.CandidateUserId, PrivacyActions.ViewProfile, cancellationToken)
            ? matchOverride
            : throw new BusinessRuleException("matching.candidate_unavailable", "This candidate can't be recommended to this member.");
}
