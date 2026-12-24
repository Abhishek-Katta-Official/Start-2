using System.Globalization;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Chat;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public static class ChatNotificationRequestBuilder
{
    public static NotificationRequest Build(ChatEventEnvelope chatEvent) =>
        new(
            NotificationSourceModules.Chat, chatEvent.EventId, chatEvent.RecipientMemberUserId, NotificationTemplateCodes.ChatMessageReceived,
            ReadVariables(chatEvent), $"/chat/{chatEvent.ConversationId}", ReadGroupKey(chatEvent.ConversationId), null, chatEvent.SenderMemberUserId, chatEvent.OccurredOn);

    public static string ReadGroupKey(Guid conversationId) => $"chat:{conversationId}";

    private static Dictionary<string, string> ReadVariables(ChatEventEnvelope chatEvent)
    {
        var variables = new Dictionary<string, string> { ["conversationId"] = chatEvent.ConversationId.ToString() };
        if (chatEvent.Sequence is { } sequence) variables["sequence"] = sequence.ToString(CultureInfo.InvariantCulture);
        return variables;
    }
}
