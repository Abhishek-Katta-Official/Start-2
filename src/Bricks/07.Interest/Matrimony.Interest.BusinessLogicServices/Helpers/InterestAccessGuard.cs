using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestAccessGuard(IMemberAccessReader memberAccess, InterestStaffScope staff)
{
    public async Task EnsureAsync(InterestActor actor, string staffPermission, CancellationToken cancellationToken)
    {
        if (!await CanAsync(actor, staffPermission, cancellationToken)) throw InterestErrors.Forbidden();
    }

    public async Task<bool> CanAsync(InterestActor actor, string staffPermission, CancellationToken cancellationToken) =>
        actor.Source switch
        {
            InterestSource.Self => actor.UserId == actor.MemberUserId,
            InterestSource.Family => await memberAccess.CanActForAsync(actor.UserId, actor.MemberUserId, MemberAccessArea.Communication, cancellationToken),
            _ => await staff.HasScopedPermissionAsync(actor.UserId, actor.MemberUserId, staffPermission, cancellationToken),
        };

    public async Task EnsureStaffCoversAsync(Guid staffUserId, InterestRequest interest, CancellationToken cancellationToken)
    {
        if (!await staff.CoversAsync(staffUserId, interest.SenderUserId, cancellationToken) && !await staff.CoversAsync(staffUserId, interest.ReceiverUserId, cancellationToken)) throw InterestErrors.NotFound();
    }
}
