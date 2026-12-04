namespace Matrimony.Search.Domain.Values;

public sealed record SearchTarget(Guid ActorUserId, Guid? MemberUserId, bool IsStaffCaller)
{
    public static SearchTarget Mine(Guid userId) => new(userId, userId, false);

    public static SearchTarget Member(Guid actorUserId, Guid memberUserId, bool isStaffCaller) => new(actorUserId, memberUserId, isStaffCaller && actorUserId != memberUserId);

    public static SearchTarget Staff(Guid actorUserId) => new(actorUserId, null, true);
}
