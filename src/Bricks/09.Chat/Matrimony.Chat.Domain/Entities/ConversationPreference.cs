using Matrimony.SharedKernel;

namespace Matrimony.Chat.Domain.Entities;

public sealed class ConversationPreference : AuditableEntity
{
    private ConversationPreference()
    {
    }

    public Guid ConversationId { get; private set; }

    public Guid MemberUserId { get; private set; }

    public long LastReadSequence { get; private set; }

    public DateTimeOffset? LastReadOn { get; private set; }

    public long LastDeliveredSequence { get; private set; }

    public DateTimeOffset? LastDeliveredOn { get; private set; }

    public int UnreadCount { get; private set; }

    public bool IsMuted { get; private set; }

    public bool IsArchived { get; private set; }

    public bool IsPinned { get; private set; }

    public static ConversationPreference Create(Guid conversationId, Guid memberUserId) => new() { ConversationId = conversationId, MemberUserId = memberUserId };

    public void CountIncoming() => (UnreadCount, IsArchived) = (UnreadCount + 1, false);

    public bool MarkRead(long upToSequence, long lastSequence, DateTimeOffset now)
    {
        if (upToSequence <= LastReadSequence) return false;
        (LastReadSequence, LastReadOn, UnreadCount) = (Math.Min(upToSequence, lastSequence), now, upToSequence >= lastSequence ? 0 : UnreadCount);
        MarkDelivered(LastReadSequence, lastSequence, now);
        return true;
    }

    public bool MarkDelivered(long upToSequence, long lastSequence, DateTimeOffset now)
    {
        var capped = Math.Min(upToSequence, lastSequence);
        if (capped <= LastDeliveredSequence) return false;
        (LastDeliveredSequence, LastDeliveredOn) = (capped, now);
        return true;
    }

    public void Apply(bool isMuted, bool isArchived, bool isPinned) => (IsMuted, IsArchived, IsPinned) = (isMuted, isArchived, isPinned);
}
