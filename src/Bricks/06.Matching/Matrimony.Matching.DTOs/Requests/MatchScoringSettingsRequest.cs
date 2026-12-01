namespace Matrimony.Matching.DTOs.Requests;

public sealed record MatchScoringSettingsRequest(
    int Age,
    int Location,
    int Education,
    int Career,
    int Income,
    int Lifestyle,
    int Family,
    int Preferences,
    int Horoscope,
    bool IsHoroscopeEnabled,
    int DailyRecommendationLimit);
