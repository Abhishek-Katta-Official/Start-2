using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.Models.ValueObjects;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class ProfileMatchScorer
{
    public static MatchEvaluation Evaluate(MemberProfile profile, ProfileSearchRequest request)
    {
        var applicable = ListRankedCriteria(profile, request).Where(criterion => criterion.Preferred is { Count: > 0 }).ToList();
        var matched = applicable.Where(criterion => criterion.Preferred.ContainsIgnoringCase(criterion.Actual)).Select(criterion => criterion.Label).ToList();
        return applicable.Count == 0 ? new MatchEvaluation(null, []) : new MatchEvaluation((int)Math.Round(matched.Count * 100.0 / applicable.Count), matched);
    }

    private static (string Label, IReadOnlyList<string>? Preferred, string? Actual)[] ListRankedCriteria(MemberProfile profile, ProfileSearchRequest request) =>
    [
        ("Religion", request.RankReligions, profile.Lifestyle.Religion),
        ("City", request.RankCities, profile.Personal.City),
        ("Education", request.RankEducations, profile.Career.HighestEducation),
        ("Mother tongue", request.RankMotherTongues, profile.Personal.MotherTongue),
    ];
}
