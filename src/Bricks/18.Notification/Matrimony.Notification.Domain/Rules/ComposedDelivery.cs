using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public sealed record ComposedDelivery(DeliveryChannel Channel, ComposedContent? Content, string? FailureCode);
