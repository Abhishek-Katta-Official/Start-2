using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.DTOs.Responses;

namespace Matrimony.Chat.BusinessLogicServices.Mappers;

public static class ConversationMapper
{
    public static ConversationResponse MapToResponse(this Conversation conversation, Guid memberUserId, IEnumerable<ConversationPreference> preferences) =>
        conversation.MapToResponse(memberUserId, preferences.Where(preference => preference.ConversationId == conversation.Id).ToList());

    private static ConversationResponse MapToResponse(this Conversation conversation, Guid memberUserId, List<ConversationPreference> preferences) =>
        conversation.MapToResponse(memberUserId, preferences.Find(preference => preference.MemberUserId == memberUserId), preferences.Find(preference => preference.MemberUserId != memberUserId));

    private static ConversationResponse MapToResponse(this Conversation conversation, Guid memberUserId, ConversationPreference? preference, ConversationPreference? counterpart) =>
        new(
            conversation.Id, conversation.ConversationNumber, conversation.OtherMember(memberUserId), conversation.Status.ToString(), conversation.StatusReason, conversation.OpenedOn,
            conversation.LastMessageOn, conversation.LastMessagePreview, conversation.LastSequence, preference?.LastReadSequence ?? 0, preference?.UnreadCount ?? 0,
            preference?.IsMuted ?? false, preference?.IsArchived ?? false, preference?.IsPinned ?? false, conversation.Status == ConversationStatus.Active,
            counterpart?.LastDeliveredSequence ?? 0);

    public static ChatMessageResponse MapToResponse(this ChatMessage message, Guid memberUserId) =>
        new(message.Id, message.Sequence, message.SenderMemberUserId, message.SenderMemberUserId == memberUserId, message.IsDelegated, message.MessageType.ToString(), message.Text, message.Status.ToString(), message.SentOn, message.EditedOn, message.ClientMessageId);

    public static ChatMessagePageResponse MapToPage(this IReadOnlyList<ChatMessage> messages, Guid memberUserId, Conversation conversation) =>
        new(messages.Select(message => message.MapToResponse(memberUserId)).ToList(), messages.Count > 0 && messages[0].Sequence > 1 ? messages[0].Sequence : null, conversation.LastSequence);
}
