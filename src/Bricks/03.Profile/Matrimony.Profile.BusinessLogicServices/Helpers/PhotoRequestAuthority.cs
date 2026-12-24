using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoRequestAuthority(ProfileAccessResolver access, IUserDirectory users)
{
    public async Task EnsureCanActAsync(PhotoRequestActor actor, CancellationToken cancellationToken)
    {
        if (!await access.CanManageAsync(actor.ActorUserId, actor.MemberUserId, ProfilePermissions.MediaModerate, cancellationToken)) throw ProfileErrors.Forbidden();
    }

    public async Task EnsureCanDecideAsync(PhotoRequestActor actor, CancellationToken cancellationToken)
    {
        await EnsureCanActAsync(actor, cancellationToken);
        if (actor.ActorUserId != actor.MemberUserId && await users.IsStaffAsync(actor.ActorUserId, cancellationToken)) throw ProfileErrors.Forbidden();
    }
}
