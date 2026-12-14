namespace Matrimony.Integrations.Abstractions.Notifications;

public sealed record NotificationReceipt(string Provider, string ProviderMessageId, bool IsAccepted, NotificationFailureKind FailureKind = NotificationFailureKind.None, string? FailureCode = null);
