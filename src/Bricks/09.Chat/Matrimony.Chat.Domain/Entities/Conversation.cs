using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Chat.Domain.Entities;

public sealed class Conversation : AuditableEntity
{
    private Conversation()
    {
    }

    public string ConversationNumber { get; private set; } = string.Empty;

    public Guid MemberAUserId { get; private set; }

    public Guid MemberBUserId { get; private set; }

    public ConversationStatus Status { get; private set; }

    public string? StatusReason { get; private set; }

    public Guid OpenedByUserId { get; private set; }

    public DateTimeOffset OpenedOn { get; private set; }

    public long LastSequence { get; private set; }

    public DateTimeOffset? LastMessageOn { get; private set; }

    public string? LastMessagePreview { get; private set; }

    public DateTimeOffset? ClosedOn { get; private set; }

    public static Conversation Open(string conversationNumber, Guid memberUserId, Guid otherMemberUserId, Guid openedByUserId, DateTimeOffset now)
    {
        if (memberUserId == otherMemberUserId) throw ChatErrors.Invalid("invalid_pair", "Choose another member to chat with.");
        var (first, second) = memberUserId.CompareTo(otherMemberUserId) < 0 ? (memberUserId, otherMemberUserId) : (otherMemberUserId, memberUserId);
        return new Conversation { ConversationNumber = conversationNumber, MemberAUserId = first, MemberBUserId = second, Status = ConversationStatus.Active, StatusReason = ChatReasons.Opened, OpenedByUserId = openedByUserId, OpenedOn = now };
    }

    public bool Involves(Guid memberUserId) => MemberAUserId == memberUserId || MemberBUserId == memberUserId;

    public Guid OtherMember(Guid memberUserId) => MemberAUserId == memberUserId ? MemberBUserId : MemberAUserId;

    public void EnsureCanSend()
    {
        if (Status != ConversationStatus.Active) throw ChatErrors.ConversationNotActive(Status.ToString());
    }

    public long RecordMessage(string preview, DateTimeOffset now)
    {
        (LastSequence, LastMessageOn, LastMessagePreview) = (LastSequence + 1, now, ChatMessageRules.Preview(preview));
        return LastSequence;
    }

    public void RecordDeletion(long sequence)
    {
        if (sequence == LastSequence) LastMessagePreview = null;
    }

    public ConversationStatusChange MoveTo(ConversationStatus next, string reason, DateTimeOffset now)
    {
        ConversationLifecycle.EnsureCanMove(Status, next);
        var change = new ConversationStatusChange(Status, next, reason);
        (Status, StatusReason, ClosedOn) = (next, reason, next == ConversationStatus.Closed ? now : ClosedOn);
        return change;
    }
}
