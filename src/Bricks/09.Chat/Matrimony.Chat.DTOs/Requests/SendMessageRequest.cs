namespace Matrimony.Chat.DTOs.Requests;

public sealed record SendMessageRequest(string ClientMessageId, string Text);
