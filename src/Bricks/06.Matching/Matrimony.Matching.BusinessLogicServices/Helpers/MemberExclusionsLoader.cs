using Matrimony.Matching.Domain.Repositories;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed class MemberExclusionsLoader(IMatchRecommendationRepository recommendations, IMatchOverrideRepository overrides, MatchPrivacyGuard privacy)
{
    public async Task<MemberExclusions> LoadAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var withheld = await privacy.ListWithheldAsync(memberUserId, cancellationToken);
        return new(
            (await recommendations.ListDismissedCandidateIdsAsync(memberUserId, cancellationToken)).ToHashSet(),
            await overrides.ListForMemberAsync(memberUserId, cancellationToken),
            withheld.UserIds.ToHashSet(),
            withheld.IsActorRestricted);
    }
}
