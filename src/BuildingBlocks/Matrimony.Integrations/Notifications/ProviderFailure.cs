using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Integrations.Notifications;

public sealed record ProviderFailure(NotificationFailureKind Kind, string Code)
{
    public NotificationReceipt ToReceipt(string provider) => new(provider, string.Empty, false, Kind, Code);
}
