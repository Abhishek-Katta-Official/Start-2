using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Values;

public sealed record BureauPlacement(Guid? BranchId, Guid? MatchmakerId)
{
    public static BureauPlacement Of(MemberAccount member) => new(member.BranchId, member.MatchmakerId);
}
