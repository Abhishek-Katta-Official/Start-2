using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class MemberServiceGuard(IMemberAccessReader memberAccess, IMatchmakerAssignmentRepository assignments, IPermissionReader permissions)
{
    public async Task EnsureAsync(MatchmakerServiceActor actor, CancellationToken cancellationToken)
    {
        var isAllowed = await memberAccess.CanActForAsync(actor.UserId, actor.MemberUserId, MemberAccessArea.Communication, cancellationToken);
        if (!isAllowed || await IsStaffForAnotherAsync(actor, cancellationToken) || await IsOwnMatchmakerAsync(actor, cancellationToken)) throw MatchmakerErrors.Forbidden();
    }

    private async Task<bool> IsStaffForAnotherAsync(MatchmakerServiceActor actor, CancellationToken cancellationToken) =>
        actor.UserId != actor.MemberUserId && await permissions.HasPermissionAsync(actor.UserId, MatchmakerPermissions.WorkspaceView, cancellationToken);

    private async Task<bool> IsOwnMatchmakerAsync(MatchmakerServiceActor actor, CancellationToken cancellationToken) =>
        (await assignments.ReadActiveAsync(actor.MemberUserId, cancellationToken))?.MatchmakerUserId == actor.UserId;
}
