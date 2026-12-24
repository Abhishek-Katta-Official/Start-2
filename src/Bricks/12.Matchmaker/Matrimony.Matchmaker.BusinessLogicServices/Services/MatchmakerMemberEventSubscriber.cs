using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerMemberEventSubscriber(AssignmentWriter writer, IMatchmakerAssignmentRepository assignments, IMemberPlacementReader placements, IMatchmakerMemberEraser eraser) : IMemberEventSubscriber
{
    public Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken) => memberEvent.EventType switch
    {
        MemberEventTypes.MemberClosed or MemberEventTypes.MemberMerged => writer.ReleaseAsync(memberEvent.MemberUserId, null, AssignmentReasons.MembershipClosed, cancellationToken),
        MemberEventTypes.MemberBranchTransferred or MemberEventTypes.MemberTenantTransferred => ReleaseWhenMovedAsync(memberEvent.MemberUserId, cancellationToken),
        MemberEventTypes.MemberDeletionRequested => ForgetAsync(memberEvent.MemberUserId, cancellationToken),
        _ => Task.CompletedTask
    };

    private async Task ReleaseWhenMovedAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var assignment = await assignments.ReadActiveAsync(memberUserId, cancellationToken);
        if (assignment is null || (await placements.ReadAsync(memberUserId, cancellationToken)).BranchId == assignment.BranchId) return;
        await writer.ReleaseAsync(memberUserId, null, AssignmentReasons.BranchChanged, cancellationToken);
    }

    private async Task ForgetAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        await writer.ReleaseAsync(memberUserId, null, AssignmentReasons.MembershipClosed, cancellationToken);
        await eraser.EraseAsync(memberUserId, cancellationToken);
    }
}
