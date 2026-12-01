using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.DTOs.Requests;
using Matrimony.Matching.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Mappers;

public static class MatchOverrideMapper
{
    public static MatchOverride MapToEntity(this MatchOverrideRequest request, Guid matchmakerUserId) =>
        MatchOverride.Create(request.MemberUserId, request.CandidateUserId, EnumReader.Read<MatchOverrideKind>(request.Kind, "Kind"), request.Note, matchmakerUserId);

    public static MatchOverrideResponse MapToResponse(this MatchOverride entity, MatchProfileSnapshot? candidate) =>
        new(
            entity.Id,
            entity.MemberUserId,
            entity.CandidateUserId,
            candidate?.DisplayName ?? "Profile not published",
            entity.Kind.ToString(),
            entity.Note,
            entity.MatchmakerUserId,
            entity.CreatedOn);

    public static IReadOnlyList<MatchOverrideResponse> MapToResponses(this IEnumerable<MatchOverride> entities, IReadOnlyDictionary<Guid, MatchProfileSnapshot> candidates) =>
        entities.Select(entity => entity.MapToResponse(candidates.GetValueOrDefault(entity.CandidateUserId))).ToList();
}
