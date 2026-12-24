using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class InterestActivityRules
{
    private static readonly IReadOnlyDictionary<string, string> SenderActions = new Dictionary<string, string>
    {
        [InterestEventTypes.InterestCreated] = MatchmakerActivityActions.InterestSent,
        [InterestEventTypes.InterestWithdrawn] = MatchmakerActivityActions.InterestWithdrawn,
        [InterestEventTypes.InterestReminderDue] = MatchmakerActivityActions.InterestReminded,
        [InterestEventTypes.InterestInformationResponded] = MatchmakerActivityActions.InformationSent,
        [InterestEventTypes.InterestConnectionClosed] = MatchmakerActivityActions.ConnectionClosed,
    };

    private static readonly IReadOnlyDictionary<string, string> ReceiverActions = new Dictionary<string, string>
    {
        [InterestEventTypes.InterestAccepted] = MatchmakerActivityActions.InterestAccepted,
        [InterestEventTypes.InterestDeclined] = MatchmakerActivityActions.InterestDeclined,
        [InterestEventTypes.InterestInformationRequested] = MatchmakerActivityActions.InformationRequested,
        [InterestEventTypes.InterestConnectionClosed] = MatchmakerActivityActions.ConnectionClosed,
    };

    public static IReadOnlyList<ReportedAction> List(InterestEventEnvelope interestEvent) =>
        InterestEventActor.Read(interestEvent.Payload) is { } actor
            ? new[]
            {
                Describe(interestEvent, actor, SenderActions, interestEvent.SenderUserId, interestEvent.ReceiverUserId),
                Describe(interestEvent, actor, ReceiverActions, interestEvent.ReceiverUserId, interestEvent.SenderUserId)
            }.OfType<ReportedAction>().ToList()
            : [];

    private static ReportedAction? Describe(InterestEventEnvelope interestEvent, InterestEventActor actor, IReadOnlyDictionary<string, string> actions, Guid? memberUserId, Guid? otherUserId) =>
        actions.TryGetValue(interestEvent.EventType, out var action) && memberUserId is { } member && member != actor.UserId && Represents(interestEvent, actor, member)
            ? new ReportedAction(interestEvent.EventId, action, actor.UserId, member, otherUserId, interestEvent.OccurredOn)
            : null;

    private static bool Represents(InterestEventEnvelope interestEvent, InterestEventActor actor, Guid memberUserId) =>
        interestEvent.EventType != InterestEventTypes.InterestConnectionClosed || actor.MemberUserId == memberUserId;
}
