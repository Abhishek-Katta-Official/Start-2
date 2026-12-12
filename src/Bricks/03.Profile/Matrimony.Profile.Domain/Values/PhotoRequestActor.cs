namespace Matrimony.Profile.Domain.Values;

public sealed record PhotoRequestActor(Guid MemberUserId, Guid ActorUserId)
{
    public static PhotoRequestActor Self(Guid userId) => new(userId, userId);
}
