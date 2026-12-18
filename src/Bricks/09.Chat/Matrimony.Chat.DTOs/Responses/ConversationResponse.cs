namespace Matrimony.Chat.DTOs.Responses;

public sealed record ConversationResponse(Guid Id, string ConversationNumber, Guid OtherMemberUserId, string Status, string? StatusReason, DateTimeOffset OpenedOn, DateTimeOffset? LastMessageOn, string? LastMessagePreview, long LastSequence, long LastReadSequence, int UnreadCount, bool IsMuted, bool IsArchived, bool IsPinned, bool CanSend, long CounterpartDeliveredSequence);
