using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.Domain.Values;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.SharedKernel.Chat;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class MessageSender(IChatMessageRepository messages, ConversationAccess access, ChatEligibility eligibility, ChatRecorder recorder, TimeProvider timeProvider)
{
    public async Task<ChatMessage> SendAsync(Conversation conversation, Guid memberUserId, Guid actorUserId, SendMessageRequest request, CancellationToken cancellationToken) =>
        await messages.FindByClientIdAsync(conversation.Id, actorUserId, ChatMessageRules.ReadClientMessageId(request.ClientMessageId), cancellationToken)
        ?? await SendNewAsync(conversation, new ChatMessageDraft(memberUserId, actorUserId, request.ClientMessageId, request.Text), cancellationToken);

    private async Task<ChatMessage> SendNewAsync(Conversation conversation, ChatMessageDraft draft, CancellationToken cancellationToken)
    {
        conversation.EnsureCanSend();
        await eligibility.EnsureCanChatAsync(draft.SenderMemberUserId, conversation.OtherMember(draft.SenderMemberUserId), cancellationToken);
        var message = ChatMessage.Send(conversation.Id, conversation.RecordMessage(ChatMessageRules.ReadText(draft.Text), timeProvider.GetUtcNow()), draft, timeProvider.GetUtcNow());
        messages.Add(message);
        await CountForRecipientAsync(conversation, draft.SenderMemberUserId, cancellationToken);
        return message;
    }

    private async Task CountForRecipientAsync(Conversation conversation, Guid senderMemberUserId, CancellationToken cancellationToken)
    {
        (await access.RequirePreferenceAsync(conversation, conversation.OtherMember(senderMemberUserId), cancellationToken)).CountIncoming();
        recorder.Raise(ChatEventTypes.MessageSent, conversation, senderMemberUserId, conversation.LastSequence);
    }
}
