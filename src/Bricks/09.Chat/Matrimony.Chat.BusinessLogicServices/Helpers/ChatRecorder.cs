using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Values;
using Matrimony.SharedKernel.Chat;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatRecorder(IConversationRepository conversations, IChatOutboxRepository outbox, TimeProvider timeProvider)
{
    public void RecordStatus(Conversation conversation, ConversationStatusChange change, Guid? actorUserId)
    {
        conversations.AddHistory(ConversationStatusHistory.Record(conversation.Id, change, actorUserId, timeProvider.GetUtcNow()));
        Raise(EventFor(change.To), conversation, conversation.MemberAUserId);
    }

    public void Raise(string eventType, Conversation conversation, Guid senderMemberUserId, long? sequence = null) =>
        outbox.Add(ChatOutboxMessage.Create(eventType, conversation.Id, senderMemberUserId, conversation.OtherMember(senderMemberUserId), timeProvider.GetUtcNow(), sequence));

    private static string EventFor(ConversationStatus status) =>
        status switch
        {
            ConversationStatus.Active => ChatEventTypes.ConversationReactivated,
            ConversationStatus.Closed => ChatEventTypes.ConversationClosed,
            ConversationStatus.Suspended => ChatEventTypes.ConversationSuspended,
            _ => ChatEventTypes.ConversationSuspended,
        };
}
