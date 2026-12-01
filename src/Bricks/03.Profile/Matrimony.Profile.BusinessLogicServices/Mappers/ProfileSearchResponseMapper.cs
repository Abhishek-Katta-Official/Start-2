using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.Models.ValueObjects;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileSearchResponseMapper
{
    public static ProfileSearchResponse MapToSearchResponse(this IReadOnlyList<(MemberProfile Profile, MatchEvaluation Evaluation)> ranked, int page, int pageSize, DateOnly today) =>
        new(
            ranked.Skip((page - 1) * pageSize).Take(pageSize).Select(item => item.Profile.MapToCard(today, item.Evaluation)).ToList(),
            ranked.Count,
            page,
            pageSize);
}
