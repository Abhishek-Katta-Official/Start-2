using Matrimony.Chat.Domain.Enums;

namespace Matrimony.Chat.Domain.Rules;

public static class ConversationLifecycle
{
    private static readonly IReadOnlySet<(ConversationStatus From, ConversationStatus To)> Allowed = new HashSet<(ConversationStatus, ConversationStatus)>
    {
        (ConversationStatus.Active, ConversationStatus.Suspended),
        (ConversationStatus.Active, ConversationStatus.UnderReview),
        (ConversationStatus.Active, ConversationStatus.Closed),
        (ConversationStatus.Suspended, ConversationStatus.Active),
        (ConversationStatus.Suspended, ConversationStatus.Closed),
        (ConversationStatus.UnderReview, ConversationStatus.Active),
        (ConversationStatus.UnderReview, ConversationStatus.Closed),
    };

    public static bool CanMove(ConversationStatus from, ConversationStatus to) => Allowed.Contains((from, to));

    public static void EnsureCanMove(ConversationStatus from, ConversationStatus to)
    {
        if (!CanMove(from, to)) throw ChatErrors.InvalidTransition(from.ToString(), to.ToString());
    }
}
