namespace Matrimony.Integrations.Abstractions.Notifications;

public sealed record NotificationMessage(
    NotificationChannelKind Channel,
    string Recipient,
    string TemplateCode,
    IReadOnlyDictionary<string, string> Values);
