using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public sealed record DeliveryAttemptResult(bool IsAccepted, string? Provider, string? ProviderMessageReference, DeliveryFailureKind FailureKind, string? FailureCode)
{
    public static DeliveryAttemptResult Unavailable { get; } = new(false, null, null, DeliveryFailureKind.Transient, DeliveryFailureCodes.ProviderUnavailable);
}
