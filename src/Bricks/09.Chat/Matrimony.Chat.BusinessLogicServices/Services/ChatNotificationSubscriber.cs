using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Chat;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatNotificationSubscriber(ChatNotificationGate gate, INotificationRequestPublisher publisher) : IChatEventSubscriber
{
    public async Task HandleAsync(ChatEventEnvelope chatEvent, CancellationToken cancellationToken)
    {
        if (chatEvent.EventType != ChatEventTypes.MessageSent) return;
        if (await gate.ShouldNotifyAsync(chatEvent.ConversationId, chatEvent.RecipientMemberUserId, cancellationToken)) await publisher.PublishAsync(ChatNotificationRequestBuilder.Build(chatEvent), cancellationToken);
    }
}
