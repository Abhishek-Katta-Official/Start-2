using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class DelegationWriter(IMatchmakerAssignmentRepository assignments, IMatchmakerDelegationRepository delegations, MatchmakerRecorder recorder, MatchmakerCommitter committer)
{
    public Task GrantAsync(MatchmakerServiceActor actor, DelegationGrant grant, CancellationToken cancellationToken) =>
        committer.RunAsync(async () => await GrantAsync(await assignments.RequireActiveAsync(actor.MemberUserId, cancellationToken), grant, MatchmakerActivityActions.PermissionGiven, cancellationToken), cancellationToken);

    public Task RecordAsync(MatchmakerServiceActor staff, DelegationGrant grant, CancellationToken cancellationToken) =>
        committer.RunAsync(async () =>
        {
            var assignment = await assignments.RequireServedByAsync(staff, cancellationToken);
            DelegationRules.EnsureStaffCanRecord(await delegations.ReadLatestAsync(staff.MemberUserId, cancellationToken));
            await GrantAsync(assignment, grant, MatchmakerActivityActions.PermissionRecorded, cancellationToken);
        }, cancellationToken);

    public Task WithdrawAsync(MatchmakerServiceActor actor, bool isMemberSide, CancellationToken cancellationToken) =>
        committer.RunAsync(() => PrepareWithdrawalAsync(actor, isMemberSide, cancellationToken), cancellationToken);

    private async Task GrantAsync(MatchmakerAssignment assignment, DelegationGrant grant, string action, CancellationToken cancellationToken)
    {
        (await delegations.FindActiveAsync(assignment.MemberUserId, cancellationToken))?.Replace(grant.GrantedByUserId, recorder.Now);
        var delegation = delegations.Add(MatchmakerDelegation.Grant(assignment, grant, recorder.Now));
        assignment.MarkServed(recorder.Now);
        recorder.Record(assignment, action, grant.GrantedByUserId);
        recorder.Raise(MatchmakerEventTypes.DelegationGranted, assignment, grant.GrantedByUserId, delegation.Id);
    }

    private async Task PrepareWithdrawalAsync(MatchmakerServiceActor actor, bool isMemberSide, CancellationToken cancellationToken)
    {
        if (await assignments.FindActiveAsync(actor.MemberUserId, cancellationToken) is { } assignment && await delegations.FindActiveAsync(actor.MemberUserId, cancellationToken) is { } delegation) Withdraw(assignment, delegation, actor, isMemberSide);
    }

    private void Withdraw(MatchmakerAssignment assignment, MatchmakerDelegation delegation, MatchmakerServiceActor actor, bool isMemberSide)
    {
        assignments.RequireUnchanged(assignment);
        delegation.Withdraw(actor.UserId, isMemberSide, recorder.Now);
        recorder.Record(assignment, MatchmakerActivityActions.PermissionWithdrawn, actor.UserId);
        recorder.Raise(MatchmakerEventTypes.DelegationRevoked, assignment, actor.UserId, delegation.Id);
    }
}
