namespace Matrimony.Notification.Domain.Rules;

public sealed record DeliveryPlan(QuietHoursWindow QuietHours, bool IsCapped, DateTimeOffset Now);
