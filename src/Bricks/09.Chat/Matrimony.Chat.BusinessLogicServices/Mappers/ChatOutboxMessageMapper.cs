using Matrimony.Chat.Domain.Entities;
using Matrimony.SharedKernel.Chat;

namespace Matrimony.Chat.BusinessLogicServices.Mappers;

public static class ChatOutboxMessageMapper
{
    public static ChatEventEnvelope MapToEnvelope(this ChatOutboxMessage message) =>
        new(message.Id, message.EventType, message.ConversationId, message.SenderMemberUserId, message.RecipientMemberUserId, message.OccurredOn, message.Sequence);
}
