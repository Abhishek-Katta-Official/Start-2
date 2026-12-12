using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Chat.Domain.Entities;

public sealed class ChatMessage : AuditableEntity
{
    private ChatMessage()
    {
    }

    public Guid ConversationId { get; private set; }

    public long Sequence { get; private set; }

    public Guid SenderMemberUserId { get; private set; }

    public Guid SenderUserId { get; private set; }

    public string ClientMessageId { get; private set; } = string.Empty;

    public ChatMessageType MessageType { get; private set; }

    public string? Text { get; private set; }

    public ChatMessageStatus Status { get; private set; }

    public DateTimeOffset SentOn { get; private set; }

    public DateTimeOffset? EditedOn { get; private set; }

    public DateTimeOffset? RemovedOn { get; private set; }

    public bool IsDelegated => SenderUserId != SenderMemberUserId;

    public static ChatMessage Send(Guid conversationId, long sequence, ChatMessageDraft draft, DateTimeOffset now) =>
        new()
        {
            ConversationId = conversationId, Sequence = sequence, SenderMemberUserId = draft.SenderMemberUserId, SenderUserId = draft.SenderUserId,
            ClientMessageId = ChatMessageRules.ReadClientMessageId(draft.ClientMessageId), MessageType = ChatMessageType.Text,
            Text = ChatMessageRules.ReadText(draft.Text), Status = ChatMessageStatus.Sent, SentOn = now,
        };

    public void Edit(Guid memberUserId, string? text, DateTimeOffset now)
    {
        EnsureEditable(memberUserId);
        if (now - SentOn > ChatMessageRules.EditWindow) throw ChatErrors.Invalid("edit_window_passed", "Messages can only be edited for 15 minutes after sending.");
        (Text, EditedOn) = (ChatMessageRules.ReadText(text), now);
    }

    public void Delete(Guid memberUserId, DateTimeOffset now)
    {
        EnsureEditable(memberUserId);
        (Text, Status, RemovedOn) = (null, ChatMessageStatus.Deleted, now);
    }

    private void EnsureEditable(Guid memberUserId)
    {
        if (SenderMemberUserId != memberUserId) throw ChatErrors.Invalid("not_sender", "Only the sender can change this message.");
        if (Status == ChatMessageStatus.Deleted) throw ChatErrors.Invalid("message_deleted", "This message was deleted.");
    }
}
