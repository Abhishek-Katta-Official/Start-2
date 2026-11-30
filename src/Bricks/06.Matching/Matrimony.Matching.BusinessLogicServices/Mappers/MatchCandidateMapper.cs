using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.DTOs.Responses;
using Matrimony.Matching.Models.ValueObjects;

namespace Matrimony.Matching.BusinessLogicServices.Mappers;

public static class MatchCandidateMapper
{
    public static MatchCandidateResponse MapToResponse(this MatchCandidate entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static MatchCandidateStatisticsResponse MapToResponse(this MatchCandidateStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
