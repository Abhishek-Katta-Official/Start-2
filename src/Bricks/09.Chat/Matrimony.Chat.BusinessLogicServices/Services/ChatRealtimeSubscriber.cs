using Matrimony.Chat.BusinessLogicServices.Mappers;
using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.SharedKernel.Chat;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatRealtimeSubscriber(IRealtimePublisher publisher) : IChatEventSubscriber
{
    public async Task HandleAsync(ChatEventEnvelope chatEvent, CancellationToken cancellationToken)
    {
        var message = chatEvent.MapToRealtimeMessage();
        if (message is not null) await publisher.PublishToUsersAsync([chatEvent.SenderMemberUserId, chatEvent.RecipientMemberUserId], message, cancellationToken);
    }
}
