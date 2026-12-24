namespace Matrimony.SharedKernel.Chat;

public sealed record ChatEventEnvelope(Guid EventId, string EventType, Guid ConversationId, Guid SenderMemberUserId, Guid RecipientMemberUserId, DateTimeOffset OccurredOn, long? Sequence = null);
