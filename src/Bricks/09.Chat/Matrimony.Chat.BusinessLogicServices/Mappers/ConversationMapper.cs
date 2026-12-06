using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.DTOs.Responses;

namespace Matrimony.Chat.BusinessLogicServices.Mappers;

public static class ConversationMapper
{
    public static ConversationResponse MapToResponse(this Conversation conversation, Guid memberUserId, ConversationPreference? preference) =>
        new(
            conversation.Id, conversation.ConversationNumber, conversation.OtherMember(memberUserId), conversation.Status.ToString(), conversation.StatusReason, conversation.OpenedOn,
            conversation.LastMessageOn, conversation.LastMessagePreview, conversation.LastSequence, preference?.LastReadSequence ?? 0, preference?.UnreadCount ?? 0,
            preference?.IsMuted ?? false, preference?.IsArchived ?? false, preference?.IsPinned ?? false, conversation.Status == ConversationStatus.Active);

    public static ChatMessageResponse MapToResponse(this ChatMessage message, Guid memberUserId) =>
        new(message.Id, message.Sequence, message.SenderMemberUserId, message.SenderMemberUserId == memberUserId, message.IsDelegated, message.MessageType.ToString(), message.Text, message.Status.ToString(), message.SentOn, message.EditedOn, message.ClientMessageId);

    public static ChatMessagePageResponse MapToPage(this IReadOnlyList<ChatMessage> messages, Guid memberUserId, Conversation conversation) =>
        new(messages.Select(message => message.MapToResponse(memberUserId)).ToList(), messages.Count > 0 && messages[0].Sequence > 1 ? messages[0].Sequence : null, conversation.LastSequence);
}
