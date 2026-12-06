namespace Matrimony.Chat.DTOs.Responses;

public sealed record ChatMessageResponse(Guid Id, long Sequence, Guid SenderMemberUserId, bool IsMine, bool IsDelegated, string MessageType, string? Text, string Status, DateTimeOffset SentOn, DateTimeOffset? EditedOn, string ClientMessageId);
