using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class AssignmentWriter(IMatchmakerAssignmentRepository assignments, AssignmentValidator validator, AssignmentEnder ender, MatchmakerRecorder recorder, MatchmakerCommitter committer)
{
    public Task AssignAsync(AssignmentOrder order, CancellationToken cancellationToken) =>
        committer.RunAsync(() => PrepareAsync(order, cancellationToken), cancellationToken);

    public Task ReleaseAsync(Guid memberUserId, Guid? actorUserId, string reason, CancellationToken cancellationToken) =>
        committer.RunAsync(() => PrepareReleaseAsync(memberUserId, actorUserId, reason, cancellationToken), cancellationToken);

    private async Task PrepareAsync(AssignmentOrder order, CancellationToken cancellationToken)
    {
        var current = await assignments.FindActiveAsync(order.MemberUserId, cancellationToken);
        var matchmaker = await validator.RequireAsync(order, current, cancellationToken);
        if (current?.MatchmakerId != matchmaker.Id) await ReplaceAsync(current, matchmaker, order, cancellationToken);
    }

    private async Task ReplaceAsync(MatchmakerAssignment? current, MatchmakerStaff matchmaker, AssignmentOrder order, CancellationToken cancellationToken)
    {
        if (current is not null) await ender.EndAsync(current, new AssignmentEnding(order.ActorUserId, order.EndReason, recorder.Now), cancellationToken);
        var assignment = assignments.Add(MatchmakerAssignment.Begin(matchmaker, new AssignmentStart(order.MemberUserId, order.ActorUserId, order.Reason, recorder.Now)));
        matchmaker.TakeCase();
        recorder.Record(assignment, MatchmakerActivityActions.Assigned, order.ActorUserId);
        recorder.Raise(MatchmakerEventTypes.Assigned, assignment, order.ActorUserId, assignment.Id);
    }

    private async Task PrepareReleaseAsync(Guid memberUserId, Guid? actorUserId, string reason, CancellationToken cancellationToken)
    {
        if (await assignments.FindActiveAsync(memberUserId, cancellationToken) is not { } current) return;
        await ender.EndAsync(current, new AssignmentEnding(actorUserId, reason, recorder.Now), cancellationToken);
        recorder.Raise(MatchmakerEventTypes.AssignmentEnded, current, actorUserId, current.Id);
    }
}
