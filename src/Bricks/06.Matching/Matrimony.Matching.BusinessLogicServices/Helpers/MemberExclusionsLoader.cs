using Matrimony.Matching.Domain.Repositories;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed class MemberExclusionsLoader(IMatchRecommendationRepository recommendations, IMatchOverrideRepository overrides)
{
    public async Task<MemberExclusions> LoadAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        new(
            (await recommendations.ListDismissedCandidateIdsAsync(memberUserId, cancellationToken)).ToHashSet(),
            await overrides.ListForMemberAsync(memberUserId, cancellationToken));
}
