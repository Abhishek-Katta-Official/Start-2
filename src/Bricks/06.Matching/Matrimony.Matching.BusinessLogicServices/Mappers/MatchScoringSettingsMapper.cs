using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Scoring;
using Matrimony.Matching.DTOs.Requests;
using Matrimony.Matching.DTOs.Responses;

namespace Matrimony.Matching.BusinessLogicServices.Mappers;

public static class MatchScoringSettingsMapper
{
    public static MatchWeights MapToWeights(this MatchScoringSettingsRequest request) =>
        new(request.Age, request.Location, request.Education, request.Career, request.Income, request.Lifestyle, request.Family, request.Preferences, request.Horoscope);

    public static MatchScoringSettingsResponse MapToResponse(this MatchScoringSettings settings) =>
        new(
            settings.Weights.Age,
            settings.Weights.Location,
            settings.Weights.Education,
            settings.Weights.Career,
            settings.Weights.Income,
            settings.Weights.Lifestyle,
            settings.Weights.Family,
            settings.Weights.Preferences,
            settings.Weights.Horoscope,
            settings.Weights.Total,
            settings.IsHoroscopeEnabled,
            settings.DailyRecommendationLimit,
            settings.UpdatedOn);
}
