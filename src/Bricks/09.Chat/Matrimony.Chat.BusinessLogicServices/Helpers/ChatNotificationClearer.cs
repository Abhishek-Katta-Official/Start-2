using Matrimony.Chat.Domain.Entities;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatNotificationClearer(INotificationReadMarker notifications)
{
    public Task ClearWhenAllReadAsync(ConversationPreference preference, CancellationToken cancellationToken) =>
        preference.UnreadCount == 0
            ? notifications.MarkGroupReadAsync(preference.MemberUserId, NotificationTemplateCodes.ChatMessageReceived, ChatNotificationRequestBuilder.ReadGroupKey(preference.ConversationId), cancellationToken)
            : Task.CompletedTask;
}
