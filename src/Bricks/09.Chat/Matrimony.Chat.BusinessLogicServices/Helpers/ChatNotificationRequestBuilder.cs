using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Chat;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public static class ChatNotificationRequestBuilder
{
    public static NotificationRequest Build(ChatEventEnvelope chatEvent) =>
        new(
            NotificationSourceModules.Chat, chatEvent.EventId, chatEvent.RecipientMemberUserId, NotificationTemplateCodes.ChatMessageReceived,
            new Dictionary<string, string> { ["conversationId"] = chatEvent.ConversationId.ToString() }, $"/chat/{chatEvent.ConversationId}", $"chat:{chatEvent.ConversationId}", null, chatEvent.SenderMemberUserId, chatEvent.OccurredOn);
}
