using Matrimony.Matching.Domain.Rules;
using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel;

namespace Matrimony.Matching.Domain.Entities;

public sealed class MatchScoringSettings : AuditableEntity
{
    public const int DefaultDailyRecommendationLimit = 20;

    private MatchScoringSettings()
    {
    }

    public MatchWeights Weights { get; private set; } = MatchWeights.Default;

    public bool IsHoroscopeEnabled { get; private set; }

    public int DailyRecommendationLimit { get; private set; }

    public static MatchScoringSettings CreateDefault() =>
        new() { Weights = MatchWeights.Default, IsHoroscopeEnabled = true, DailyRecommendationLimit = DefaultDailyRecommendationLimit };

    public void Update(MatchWeights weights, bool isHoroscopeEnabled, int dailyRecommendationLimit)
    {
        Weights = MatchScoringRules.EnsureValid(weights);
        IsHoroscopeEnabled = isHoroscopeEnabled;
        DailyRecommendationLimit = MatchScoringRules.EnsureValidLimit(dailyRecommendationLimit);
    }
}
