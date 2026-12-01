using Matrimony.Matching.DTOs.Responses;

namespace Matrimony.Matching.BusinessLogicServices.Mappers;

public static class MatchRecalculationMapper
{
    public static MatchRecalculationResponse MapToRecalculationResponse(this int memberCount, int recommendationCount) =>
        new(memberCount, recommendationCount);
}
