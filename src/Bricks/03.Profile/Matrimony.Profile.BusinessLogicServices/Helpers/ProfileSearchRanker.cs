using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.Models.ValueObjects;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class ProfileSearchRanker
{
    public static IReadOnlyList<(MemberProfile Profile, MatchEvaluation Evaluation)> Rank(this IEnumerable<MemberProfile> profiles, ProfileSearchRequest request) =>
        profiles
            .Select(profile => (Profile: profile, Evaluation: ProfileMatchScorer.Evaluate(profile, request)))
            .OrderByDescending(item => item.Evaluation.Score ?? 0)
            .ThenByDescending(item => item.Profile.ReviewedOn ?? item.Profile.CreatedOn)
            .ToList();
}
