namespace Matrimony.Integrations.Abstractions.Notifications;

public sealed record NotificationReceipt(string Provider, string ProviderMessageId, bool IsAccepted);
