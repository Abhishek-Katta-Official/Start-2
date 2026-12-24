using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Shortlists;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class ShortlistActivityRules
{
    private static readonly IReadOnlyDictionary<string, string> Actions = new Dictionary<string, string>
    {
        [ShortlistEventTypes.CandidateAddedToShortlist] = MatchmakerActivityActions.ShortlistAdded,
        [ShortlistEventTypes.CandidateRemovedFromShortlist] = MatchmakerActivityActions.ShortlistRemoved,
    };

    public static ReportedAction? Find(ShortlistEventEnvelope shortlistEvent) =>
        Actions.TryGetValue(shortlistEvent.EventType, out var action) && shortlistEvent.ActorUserId != shortlistEvent.OwnerUserId
            ? new ReportedAction(shortlistEvent.EventId, action, shortlistEvent.ActorUserId, shortlistEvent.OwnerUserId, shortlistEvent.CandidateUserId, shortlistEvent.OccurredOn)
            : null;
}
