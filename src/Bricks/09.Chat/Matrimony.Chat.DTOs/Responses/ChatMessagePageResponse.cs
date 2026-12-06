namespace Matrimony.Chat.DTOs.Responses;

public sealed record ChatMessagePageResponse(IReadOnlyList<ChatMessageResponse> Messages, long? OlderCursor, long LastSequence);
