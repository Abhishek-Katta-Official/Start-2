using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.DTOs.Responses;
using Matrimony.Member.Models.ValueObjects;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberAccountMapper
{
    public static MemberAccountResponse MapToResponse(this MemberAccount entity) =>
        new(
            entity.Id,
            entity.UserId,
            entity.PublicId,
            entity.MemberNumber,
            entity.MemberType.ToString(),
            entity.ProfileFor.ToString(),
            entity.CreationMode.ToString(),
            entity.MatchmakingPath.ToString(),
            entity.BranchId,
            entity.MatchmakerId,
            entity.Status.ToString(),
            entity.RegisteredOn,
            entity.ActivatedOn,
            entity.SuspendedOn,
            entity.ClosedOn,
            entity.ClosureReasonCode,
            entity.IsTestRecord,
            entity.MergedIntoMemberId,
            entity.CreatedOn);

    public static IReadOnlyList<MemberAccountResponse> MapToResponses(this IEnumerable<MemberAccount> entities) =>
        entities.Select(entity => entity.MapToResponse()).ToList();

    public static MemberAccountStatistics MapToStatistics(this IReadOnlyList<MemberAccount> members) =>
        new(
            members.Count,
            members.Count(member => member.Status == MemberAccountStatus.Active),
            members.Count(member => member.Status is MemberAccountStatus.Closed or MemberAccountStatus.Merged or MemberAccountStatus.Inactive));

    public static MemberAccountStatisticsResponse MapToResponse(this MemberAccountStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
