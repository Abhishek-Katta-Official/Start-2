using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class ChangeRequestWriter(IMatchmakerAssignmentRepository assignments, MatchmakerRecorder recorder, MatchmakerCommitter committer)
{
    public Task AskAsync(MatchmakerServiceActor actor, string reason, CancellationToken cancellationToken) =>
        committer.RunAsync(async () =>
        {
            var assignment = await assignments.RequireActiveAsync(actor.MemberUserId, cancellationToken);
            assignment.AskForChange(reason, recorder.Now);
            recorder.Record(assignment, MatchmakerActivityActions.ChangeRequested, actor.UserId);
            recorder.Raise(MatchmakerEventTypes.ChangeRequested, assignment, actor.UserId, assignment.Id);
        }, cancellationToken);
}
