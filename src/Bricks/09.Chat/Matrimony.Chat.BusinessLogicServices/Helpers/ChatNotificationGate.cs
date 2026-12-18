using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Repositories;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatNotificationGate(IConversationRepository conversations)
{
    public async Task<bool> ShouldNotifyAsync(Guid conversationId, Guid recipientMemberUserId, CancellationToken cancellationToken)
    {
        var conversation = await conversations.FindAsync(conversationId, cancellationToken);
        if (conversation is not { Status: ConversationStatus.Active }) return false;
        var preference = await conversations.FindPreferenceAsync(conversationId, recipientMemberUserId, cancellationToken);
        return preference is not { IsMuted: true };
    }
}
