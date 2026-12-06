namespace Matrimony.Chat.Domain.Rules;

public static class ChatMessageRules
{
    public const int MaximumTextLength = 2000;

    public const int MaximumClientMessageIdLength = 64;

    public const int PreviewLength = 80;

    public static readonly TimeSpan EditWindow = TimeSpan.FromMinutes(15);

    public static string ReadText(string? text) =>
        text?.Trim() is { Length: > 0 and <= MaximumTextLength } trimmed
            ? trimmed
            : throw ChatErrors.Invalid("invalid_message", $"A message needs 1 to {MaximumTextLength} characters.");

    public static string ReadClientMessageId(string? clientMessageId) =>
        clientMessageId?.Trim() is { Length: > 0 and <= MaximumClientMessageIdLength } trimmed
            ? trimmed
            : throw ChatErrors.Invalid("invalid_client_message_id", $"Send a client message id of 1 to {MaximumClientMessageIdLength} characters so retries are safe.");

    public static string Preview(string text) => text.Length <= PreviewLength ? text : text[..PreviewLength] + "…";
}
