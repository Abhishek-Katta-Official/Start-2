using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class MatchmakerRecorder(IMatchmakerActivityRepository activities, IMatchmakerOutboxRepository outbox, TimeProvider timeProvider)
{
    public DateTimeOffset Now => timeProvider.GetUtcNow();

    public void Record(MatchmakerAssignment assignment, string action, Guid? actorUserId, Guid? targetUserId = null) =>
        activities.Add(MatchmakerActivity.Record(assignment, new ActivityDraft(action, actorUserId, Now, targetUserId)));

    public void Report(MatchmakerAssignment assignment, ReportedAction reported) =>
        activities.Add(MatchmakerActivity.Record(assignment, new ActivityDraft(reported.Action, reported.ActorUserId, reported.OccurredOn, reported.TargetUserId, reported.SourceEventId)));

    public void RecordCapacity(MatchmakerStaff matchmaker, int earlierLimit, Guid actorUserId) =>
        RecordAbout(matchmaker, MatchmakerActivityActions.CapacityChanged, $"{earlierLimit} to {matchmaker.CapacityLimit}", actorUserId);

    public void RecordAbout(MatchmakerStaff matchmaker, string action, string? detail, Guid actorUserId) =>
        activities.Add(MatchmakerActivity.RecordAbout(matchmaker, action, detail, actorUserId, Now));

    public void Raise(string eventType, MatchmakerAssignment assignment, Guid? actorUserId, Guid subjectId) =>
        outbox.Add(MatchmakerOutboxMessage.Create(eventType, assignment, actorUserId, subjectId, Now));
}
