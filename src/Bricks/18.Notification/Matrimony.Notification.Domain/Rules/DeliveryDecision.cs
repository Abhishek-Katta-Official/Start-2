using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public sealed record DeliveryDecision(DeliveryVerdict Verdict, string? ReasonCode = null, DateTimeOffset? NextAttemptOn = null)
{
    public static DeliveryDecision Send { get; } = new(DeliveryVerdict.Send);

    public static DeliveryDecision Suppress(string reasonCode) => new(DeliveryVerdict.Suppress, reasonCode);

    public static DeliveryDecision Defer(DateTimeOffset nextAttemptOn) => new(DeliveryVerdict.Defer, null, nextAttemptOn);
}
