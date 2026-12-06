using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Rules;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatPrivacySafetySubscriber(ConversationPairUpdater updater) : IPrivacySafetyEventSubscriber
{
    public Task HandleAsync(PrivacySafetyEventEnvelope safetyEvent, CancellationToken cancellationToken) =>
        safetyEvent.RelatedUserId is not { } other ? Task.CompletedTask
        : safetyEvent.EventType switch
        {
            PrivacySafetyEventTypes.MemberBlocked => updater.MoveAsync(safetyEvent.SubjectUserId, other, ConversationStatus.Suspended, ChatReasons.MemberBlocked, _ => true, cancellationToken),
            PrivacySafetyEventTypes.MemberUnblocked => updater.MoveAsync(safetyEvent.SubjectUserId, other, ConversationStatus.Active, ChatReasons.MemberUnblocked, conversation => conversation.StatusReason == ChatReasons.MemberBlocked, cancellationToken),
            _ => Task.CompletedTask,
        };
}
