using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.Models.ValueObjects;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public static class ProfileMatchScorer
{
    public static MatchEvaluation Evaluate(MemberProfile profile, ProfileSearchRequest request)
    {
        var criteria = new (string Label, IReadOnlyList<string>? Preferred, string? Actual)[]
        {
            ("Religion", request.RankReligions, profile.Religion),
            ("City", request.RankCities, profile.City),
            ("Education", request.RankEducations, profile.HighestEducation),
            ("Mother tongue", request.RankMotherTongues, profile.MotherTongue),
        };

        var applicable = criteria.Where(criterion => criterion.Preferred is { Count: > 0 }).ToList();
        if (applicable.Count == 0)
        {
            return new MatchEvaluation(null, []);
        }

        var matched = applicable
            .Where(criterion => criterion.Actual is not null
                && criterion.Preferred!.Contains(criterion.Actual, StringComparer.OrdinalIgnoreCase))
            .Select(criterion => criterion.Label)
            .ToList();

        return new MatchEvaluation((int)Math.Round(matched.Count * 100.0 / applicable.Count), matched);
    }
}
