using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.DTOs.Responses;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Matching.BusinessLogicServices.Mappers;

public static class MatchRecommendationMapper
{
    public static MatchRecommendationResponse MapToResponse(this MatchRecommendation entity, MatchProfileSnapshot candidate, IReadOnlyList<VerifiedAttribute>? verified) =>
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
            entity.RecommendedOn,
            verified?.Select(attribute => attribute.TypeCode).ToList() ?? []);

    public static IReadOnlyList<MatchRecommendationResponse> MapToResponses(this IEnumerable<MatchRecommendation> entities, IReadOnlyDictionary<Guid, MatchProfileSnapshot> candidates, IReadOnlyDictionary<Guid, IReadOnlyList<VerifiedAttribute>> verified) =>
        entities
            .Where(entity => candidates.ContainsKey(entity.CandidateUserId))
            .Select(entity => entity.MapToResponse(candidates[entity.CandidateUserId], verified.GetValueOrDefault(entity.CandidateUserId)))
            .ToList();
}
