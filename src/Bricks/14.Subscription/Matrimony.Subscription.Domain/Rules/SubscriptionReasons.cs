namespace Matrimony.Subscription.Domain.Rules;

public static class SubscriptionReasons
{
    public const string Requested = "requested";
    public const string FreePlan = "free_plan";
    public const string PaymentVerified = "payment_verified";
    public const string PaymentFailed = "payment_failed";
    public const string Replaced = "replaced_by_new_plan";
    public const string CancelledByMember = "cancelled_by_member";
    public const string CancelledByStaff = "cancelled_by_staff";
    public const string CancelledAtPeriodEnd = "cancelled_at_period_end";
    public const string TermEnded = "term_ended";
}
