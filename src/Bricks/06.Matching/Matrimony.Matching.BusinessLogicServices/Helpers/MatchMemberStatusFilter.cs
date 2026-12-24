using Matrimony.Matching.Domain.Entities;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed class MatchMemberStatusFilter(IMemberStatusReader statuses)
{
    public async Task<IReadOnlyList<MatchProfileSnapshot>> KeepActiveAsync(IReadOnlyList<MatchProfileSnapshot> profiles, CancellationToken cancellationToken)
    {
        var byUser = await statuses.ListStatusesAsync(profiles.Select(profile => profile.UserId).ToList(), cancellationToken);
        return profiles.Where(profile => !MemberStatusRules.IsStopped(byUser.GetValueOrDefault(profile.UserId))).ToList();
    }

    public async Task<IReadOnlyList<MatchRecommendation>> KeepActiveAsync(IReadOnlyList<MatchRecommendation> recommendations, CancellationToken cancellationToken)
    {
        var byUser = await statuses.ListStatusesAsync(recommendations.Select(recommendation => recommendation.CandidateUserId).ToList(), cancellationToken);
        return recommendations.Where(recommendation => !MemberStatusRules.IsStopped(byUser.GetValueOrDefault(recommendation.CandidateUserId))).ToList();
    }
}
