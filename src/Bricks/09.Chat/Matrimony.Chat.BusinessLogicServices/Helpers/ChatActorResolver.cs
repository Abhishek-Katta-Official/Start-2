using Matrimony.Chat.Domain.Rules;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatActorResolver(IMemberAccessReader memberAccess)
{
    public async Task<Guid> ResolveMemberAsync(Guid actorUserId, Guid? memberUserId, CancellationToken cancellationToken) =>
        memberUserId is not { } represented || represented == actorUserId ? actorUserId
        : await memberAccess.CanActForAsync(actorUserId, represented, MemberAccessArea.Communication, cancellationToken) ? represented
        : throw ChatErrors.Forbidden();
}
