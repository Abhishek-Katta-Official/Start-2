using Matrimony.SharedKernel;

namespace Matrimony.Chat.Domain.Entities;

public sealed class ChatOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private ChatOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid ConversationId { get; private set; }

    public Guid SenderMemberUserId { get; private set; }

    public Guid RecipientMemberUserId { get; private set; }

    public long? Sequence { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static ChatOutboxMessage Create(string eventType, Guid conversationId, Guid senderMemberUserId, Guid recipientMemberUserId, DateTimeOffset now, long? sequence = null) =>
        new() { EventType = eventType, ConversationId = conversationId, SenderMemberUserId = senderMemberUserId, RecipientMemberUserId = recipientMemberUserId, OccurredOn = now, Sequence = sequence };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
