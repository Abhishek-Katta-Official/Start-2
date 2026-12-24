using Matrimony.Chat.Domain.Entities;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Notifications;
using Microsoft.Extensions.Logging;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatNotificationClearer(INotificationReadMarker notifications, ILogger<ChatNotificationClearer> logger)
{
    public async Task ClearWhenAllReadAsync(ConversationPreference preference, CancellationToken cancellationToken)
    {
        try
        {
            await ClearAsync(preference, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "The notification of conversation {ConversationId} was not cleared.", preference.ConversationId);
        }
    }

    private Task ClearAsync(ConversationPreference preference, CancellationToken cancellationToken) =>
        preference.UnreadCount == 0
            ? notifications.MarkGroupReadAsync(preference.MemberUserId, NotificationTemplateCodes.ChatMessageReceived, ChatNotificationRequestBuilder.ReadGroupKey(preference.ConversationId), cancellationToken)
            : Task.CompletedTask;
}
