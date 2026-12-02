using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberClock(TimeProvider timeProvider)
{
    public DateTimeOffset Now => timeProvider.GetUtcNow();

    public ChangeContext For(Guid actorUserId) =>
        new(actorUserId == MemberActors.System ? null : actorUserId, timeProvider.GetUtcNow(), Guid.NewGuid());
}
