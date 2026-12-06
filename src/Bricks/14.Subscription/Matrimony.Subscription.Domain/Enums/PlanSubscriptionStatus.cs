namespace Matrimony.Subscription.Domain.Enums;

public enum PlanSubscriptionStatus
{
    PendingPayment,
    Trialing,
    Active,
    PastDue,
    GracePeriod,
    Paused,
    Cancelled,
    Expired,
    Suspended
}
