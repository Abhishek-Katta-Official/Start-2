using Matrimony.Member.Domain.Entities;
using Matrimony.Member.DTOs.Responses;
using Matrimony.Member.Models.ValueObjects;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberAccountMapper
{
    public static MemberAccountResponse MapToResponse(this MemberAccount entity) =>
        new(
            entity.Id,
            entity.UserId,
            entity.ProfileFor.ToString(),
            entity.CreationMode.ToString(),
            entity.MatchmakingPath.ToString(),
            entity.BranchId,
            entity.MatchmakerId,
            entity.Status.ToString(),
            entity.CreatedOn);

    public static MemberAccountStatisticsResponse MapToResponse(this MemberAccountStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
