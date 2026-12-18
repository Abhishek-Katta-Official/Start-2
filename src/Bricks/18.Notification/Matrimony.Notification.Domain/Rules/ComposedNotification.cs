namespace Matrimony.Notification.Domain.Rules;

public sealed record ComposedNotification(ComposedContent InApp, IReadOnlyList<ComposedDelivery> Deliveries);
