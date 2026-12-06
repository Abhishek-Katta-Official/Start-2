using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Values;

namespace Matrimony.Subscription.Tests;

public static class SubscriptionTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    public static readonly Guid Member = Guid.Parse("019b0000-0000-7000-8000-00000000a11c");

    public static PlanDraft Draft(string code = "PREMIUM", long? price = 399900, int? days = 90, PlanKind kind = PlanKind.MembershipPlan, params PlanEntitlementDraft[] entitlements) =>
        new(code, "Premium", "Serious matchmaking", price, "INR", true, kind, days, 3, ["Chat"], entitlements);

    public static SubscriptionPlan PublishedPlan(string code = "PREMIUM", long? price = 399900, int? days = 90, params PlanEntitlementDraft[] entitlements)
    {
        var plan = SubscriptionPlan.Draft(Draft(code, price, days, PlanKind.MembershipPlan, entitlements), 1);
        plan.Publish(Now);
        return plan;
    }

    public static PlanSubscription Opened(SubscriptionPlan plan) =>
        PlanSubscription.Open(new SubscriptionOpening(Member, "SUB-000001", null, null), plan, Now);

    public static PlanSubscription Active(SubscriptionPlan plan)
    {
        var subscription = Opened(plan);
        subscription.Activate("payment_verified", Now);
        return subscription;
    }

    public static PlanEntitlementDraft Feature(string code, int? limit = null) => new(code, limit, EntitlementResetPeriod.None);
}
