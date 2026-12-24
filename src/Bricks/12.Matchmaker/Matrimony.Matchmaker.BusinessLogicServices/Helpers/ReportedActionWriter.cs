using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class ReportedActionWriter(IMatchmakerAssignmentRepository assignments, IMatchmakerActivityRepository activities, MatchmakerRecorder recorder, MatchmakerCommitter committer)
{
    public Task WriteAsync(ReportedAction reported, CancellationToken cancellationToken) =>
        committer.RunAsync(() => PrepareAsync(reported, cancellationToken), cancellationToken);

    private async Task PrepareAsync(ReportedAction reported, CancellationToken cancellationToken)
    {
        var assignment = await assignments.ReadServingAsync(reported.MemberUserId, reported.ActorUserId, reported.OccurredOn, cancellationToken);
        if (assignment is null || await activities.IsRecordedAsync(reported.SourceEventId, reported.MemberUserId, cancellationToken)) return;
        recorder.Report(assignment, reported);
    }
}
