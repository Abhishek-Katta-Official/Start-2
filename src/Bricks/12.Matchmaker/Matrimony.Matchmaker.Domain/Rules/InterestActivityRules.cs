using System.Text.Json;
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
        ReadActor(interestEvent.Payload) is { } actorUserId && !IsOwnConnection(interestEvent, actorUserId)
            ? new[]
            {
                Describe(interestEvent, actorUserId, SenderActions, interestEvent.SenderUserId, interestEvent.ReceiverUserId),
                Describe(interestEvent, actorUserId, ReceiverActions, interestEvent.ReceiverUserId, interestEvent.SenderUserId)
            }.OfType<ReportedAction>().ToList()
            : [];

    private static bool IsOwnConnection(InterestEventEnvelope interestEvent, Guid actorUserId) =>
        interestEvent.EventType == InterestEventTypes.InterestConnectionClosed && (actorUserId == interestEvent.SenderUserId || actorUserId == interestEvent.ReceiverUserId);

    private static ReportedAction? Describe(InterestEventEnvelope interestEvent, Guid actorUserId, IReadOnlyDictionary<string, string> actions, Guid? memberUserId, Guid? otherUserId) =>
        actions.TryGetValue(interestEvent.EventType, out var action) && memberUserId is { } member && member != actorUserId
            ? new ReportedAction(interestEvent.EventId, action, actorUserId, member, otherUserId, interestEvent.OccurredOn)
            : null;

    private static Guid? ReadActor(string payload)
    {
        using var document = JsonDocument.Parse(payload);
        return document.RootElement.TryGetProperty("ActorUserId", out var value) && value.ValueKind == JsonValueKind.String && value.TryGetGuid(out var actorUserId) ? actorUserId : null;
    }
}
