using Matrimony.Member.Domain.Entities;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class AssistedMemberMapper
{
    public static AssistedMember MapToAssistedMember(this MemberAccount member) =>
        new(member.UserId, member.MatchmakerId.GetValueOrDefault(), member.BranchId, member.UpdatedOn ?? member.CreatedOn);
}
