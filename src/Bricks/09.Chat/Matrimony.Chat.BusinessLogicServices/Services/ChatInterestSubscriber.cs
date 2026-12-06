using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Rules;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatInterestSubscriber(ConversationPairUpdater updater) : IInterestEventSubscriber
{
    public Task HandleAsync(InterestEventEnvelope interestEvent, CancellationToken cancellationToken) =>
        interestEvent is { EventType: InterestEventTypes.InterestConnectionClosed, SenderUserId: { } sender, ReceiverUserId: { } receiver }
            ? updater.MoveAsync(sender, receiver, ConversationStatus.Closed, ChatReasons.ConnectionClosed, _ => true, cancellationToken)
            : Task.CompletedTask;
}
