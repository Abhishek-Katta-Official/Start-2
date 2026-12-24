using System.Text.Json;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.SharedKernel.Chat;

namespace Matrimony.Chat.BusinessLogicServices.Mappers;

public static class ChatRealtimeMessageMapper
{
    public static RealtimeMessage? MapToRealtimeMessage(this ChatEventEnvelope chatEvent) =>
        chatEvent.EventType switch
        {
            ChatEventTypes.MessageSent => Create(RealtimeTopics.ChatMessageSent, chatEvent, new { conversationId = chatEvent.ConversationId, sequence = chatEvent.Sequence }),
            ChatEventTypes.MessagesDelivered => Create(RealtimeTopics.ChatMessagesDelivered, chatEvent, new { conversationId = chatEvent.ConversationId, upToSequence = chatEvent.Sequence }),
            ChatRevisionEvents.MessageRevised => Create(RealtimeTopics.ChatConversationChanged, chatEvent, new { conversationId = chatEvent.ConversationId, revisedSequence = chatEvent.Sequence }),
            ChatEventTypes.ConversationOpened or ChatEventTypes.ConversationReactivated => MapStatus(chatEvent, ConversationStatus.Active),
            ChatEventTypes.ConversationSuspended => MapStatus(chatEvent, ConversationStatus.Suspended),
            ChatEventTypes.ConversationClosed => MapStatus(chatEvent, ConversationStatus.Closed),
            _ => null,
        };

    private static RealtimeMessage MapStatus(ChatEventEnvelope chatEvent, ConversationStatus status) =>
        Create(RealtimeTopics.ChatConversationChanged, chatEvent, new { conversationId = chatEvent.ConversationId, status = status.ToString() });

    private static RealtimeMessage Create(string topic, ChatEventEnvelope chatEvent, object payload) =>
        new(topic, JsonSerializer.Serialize(payload), chatEvent.OccurredOn);
}
