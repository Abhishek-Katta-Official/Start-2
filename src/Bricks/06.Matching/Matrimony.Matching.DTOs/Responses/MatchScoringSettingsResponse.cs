namespace Matrimony.Matching.DTOs.Responses;

public sealed record MatchScoringSettingsResponse(
    int Age,
    int Location,
    int Education,
    int Career,
    int Income,
    int Lifestyle,
    int Family,
    int Preferences,
    int Horoscope,
    int TotalWeight,
    bool IsHoroscopeEnabled,
    int DailyRecommendationLimit,
    DateTimeOffset? UpdatedOn);
