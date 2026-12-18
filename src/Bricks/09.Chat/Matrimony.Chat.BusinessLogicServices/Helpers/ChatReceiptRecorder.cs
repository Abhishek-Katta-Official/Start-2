using Matrimony.Chat.Domain.Entities;
using Matrimony.SharedKernel.Chat;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatReceiptRecorder(ChatRecorder recorder, TimeProvider timeProvider)
{
    public void MarkDelivered(Conversation conversation, ConversationPreference preference, long upToSequence)
    {
        if (preference.MarkDelivered(upToSequence, conversation.LastSequence, timeProvider.GetUtcNow())) RaiseDelivered(conversation, preference);
    }

    public void MarkRead(Conversation conversation, ConversationPreference preference, long upToSequence)
    {
        var deliveredBefore = preference.LastDeliveredSequence;
        if (preference.MarkRead(upToSequence, conversation.LastSequence, timeProvider.GetUtcNow()) && preference.LastDeliveredSequence > deliveredBefore) RaiseDelivered(conversation, preference);
    }

    private void RaiseDelivered(Conversation conversation, ConversationPreference preference) =>
        recorder.Raise(ChatEventTypes.MessagesDelivered, conversation, preference.MemberUserId, preference.LastDeliveredSequence);
}
