using Matrimony.Subscription.Domain.Enums;

namespace Matrimony.Subscription.Domain.Rules;

public static class SubscriptionLifecycle
{
    private static readonly IReadOnlySet<(PlanSubscriptionStatus From, PlanSubscriptionStatus To)> Allowed = new HashSet<(PlanSubscriptionStatus, PlanSubscriptionStatus)>
    {
        (PlanSubscriptionStatus.PendingPayment, PlanSubscriptionStatus.Active),
        (PlanSubscriptionStatus.PendingPayment, PlanSubscriptionStatus.Cancelled),
        (PlanSubscriptionStatus.Trialing, PlanSubscriptionStatus.Active),
        (PlanSubscriptionStatus.Trialing, PlanSubscriptionStatus.Cancelled),
        (PlanSubscriptionStatus.Active, PlanSubscriptionStatus.PastDue),
        (PlanSubscriptionStatus.Active, PlanSubscriptionStatus.Paused),
        (PlanSubscriptionStatus.Active, PlanSubscriptionStatus.Cancelled),
        (PlanSubscriptionStatus.Active, PlanSubscriptionStatus.Expired),
        (PlanSubscriptionStatus.Active, PlanSubscriptionStatus.Suspended),
        (PlanSubscriptionStatus.PastDue, PlanSubscriptionStatus.GracePeriod),
        (PlanSubscriptionStatus.PastDue, PlanSubscriptionStatus.Active),
        (PlanSubscriptionStatus.PastDue, PlanSubscriptionStatus.Suspended),
        (PlanSubscriptionStatus.GracePeriod, PlanSubscriptionStatus.Active),
        (PlanSubscriptionStatus.GracePeriod, PlanSubscriptionStatus.Expired),
        (PlanSubscriptionStatus.GracePeriod, PlanSubscriptionStatus.Suspended),
        (PlanSubscriptionStatus.Paused, PlanSubscriptionStatus.Active),
        (PlanSubscriptionStatus.Paused, PlanSubscriptionStatus.Cancelled),
        (PlanSubscriptionStatus.Suspended, PlanSubscriptionStatus.Active),
        (PlanSubscriptionStatus.Suspended, PlanSubscriptionStatus.Cancelled),
    };

    public static bool CanMove(PlanSubscriptionStatus from, PlanSubscriptionStatus to) => Allowed.Contains((from, to));

    public static void EnsureCanMove(PlanSubscriptionStatus from, PlanSubscriptionStatus to)
    {
        if (!CanMove(from, to)) throw SubscriptionErrors.InvalidTransition(from.ToString(), to.ToString());
    }

    public static bool IsFinal(PlanSubscriptionStatus status) => status is PlanSubscriptionStatus.Cancelled or PlanSubscriptionStatus.Expired;
}
