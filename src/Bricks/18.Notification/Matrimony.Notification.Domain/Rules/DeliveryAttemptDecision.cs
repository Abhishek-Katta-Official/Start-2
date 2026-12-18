using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public sealed record DeliveryAttemptDecision(NotificationDeliveryStatus Status, string? FailureCode);
