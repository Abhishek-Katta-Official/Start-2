using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.DTOs.Responses;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Mappers;

public static class MatchRecommendationMapper
{
    public static MatchRecommendationResponse MapToResponse(this MatchRecommendation entity, MatchProfileSnapshot candidate) =>
        new(
            entity.Id,
            entity.CandidateUserId,
            candidate.DisplayName,
            candidate.Initials,
            candidate.Age,
            candidate.City,
            candidate.Religion,
            candidate.MotherTongue,
            candidate.HighestEducation,
            candidate.Occupation,
            candidate.MaritalStatus,
            entity.Score,
            entity.MaxScore,
            entity.Source.ToString(),
            entity.MatchmakerNote,
            entity.MatchedCriteria,
            entity.MissedCriteria,
            entity.RecommendedOn);

    public static IReadOnlyList<MatchRecommendationResponse> MapToResponses(this IEnumerable<MatchRecommendation> entities, IReadOnlyDictionary<Guid, MatchProfileSnapshot> candidates) =>
        entities
            .Where(entity => candidates.ContainsKey(entity.CandidateUserId))
            .Select(entity => entity.MapToResponse(candidates[entity.CandidateUserId]))
            .ToList();
}
