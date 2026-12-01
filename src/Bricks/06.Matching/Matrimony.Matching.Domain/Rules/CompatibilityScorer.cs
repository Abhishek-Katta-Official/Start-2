using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Scoring;

namespace Matrimony.Matching.Domain.Rules;

public static class CompatibilityScorer
{
    public static MatchEvaluation Evaluate(MatchParty member, MatchParty candidate, MatchWeights weights, bool isHoroscopeEnabled) =>
        MatchEvaluation.From(
            ListDimensions(member, candidate, isHoroscopeEnabled)
                .Select(dimension => new DimensionResult(dimension, DimensionChecks.Check(dimension, member, candidate)))
                .ToList(),
            weights);

    private static IEnumerable<MatchDimension> ListDimensions(MatchParty member, MatchParty candidate, bool isHoroscopeEnabled) =>
        Enum.GetValues<MatchDimension>().Where(dimension =>
            dimension != MatchDimension.Horoscope || (isHoroscopeEnabled && HoroscopeCompatibility.IsApplicable(member.Profile, candidate.Profile)));
}
