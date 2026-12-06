using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Chat.Domain.Entities;

public sealed class ConversationStatusHistory : AuditableEntity
{
    private ConversationStatusHistory()
    {
    }

    public Guid ConversationId { get; private set; }

    public ConversationStatus? FromStatus { get; private set; }

    public ConversationStatus ToStatus { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public Guid? ActorUserId { get; private set; }

    public DateTimeOffset ChangedOn { get; private set; }

    public static ConversationStatusHistory Record(Guid conversationId, ConversationStatusChange change, Guid? actorUserId, DateTimeOffset now) =>
        new() { ConversationId = conversationId, FromStatus = change.From, ToStatus = change.To, Reason = change.Reason, ActorUserId = actorUserId, ChangedOn = now };
}
