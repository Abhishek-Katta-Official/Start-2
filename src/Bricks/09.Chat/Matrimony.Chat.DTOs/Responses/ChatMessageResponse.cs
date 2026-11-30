namespace Matrimony.Chat.DTOs.Responses;

public sealed record ChatMessageResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
