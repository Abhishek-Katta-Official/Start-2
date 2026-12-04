using Matrimony.Interest.Domain.Enums;

namespace Matrimony.Interest.Domain.Values;

public sealed record InterestActor(Guid UserId, Guid MemberUserId, InterestSource Source)
{
    public bool IsOnBehalf => UserId != MemberUserId;

    public bool IsStaff => Source is InterestSource.Matchmaker or InterestSource.Admin;

    public static InterestActor Self(Guid memberUserId) => new(memberUserId, memberUserId, InterestSource.Self);
}
