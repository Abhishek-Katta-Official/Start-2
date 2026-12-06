using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Values;
using Matrimony.Subscription.Domain.Entities;
using static Matrimony.Subscription.Tests.SubscriptionTestData;

namespace Matrimony.Subscription.Tests;

public sealed class PlanSubscriptionTests
{
    [Fact]
    public void A_new_subscription_waits_for_payment_and_snapshots_the_price()
    {
        var subscription = Opened(PublishedPlan(price: 399900));

        Assert.Equal((PlanSubscriptionStatus.PendingPayment, 399900L, "INR", 1), (subscription.Status, subscription.PriceMinorUnits, subscription.Currency, subscription.PlanVersion));
        Assert.False(subscription.IsActiveOn(Now));
    }

    [Fact]
    public void An_on_request_or_draft_plan_cannot_be_subscribed_to()
    {
        Assert.Equal("subscription.price_on_request", Assert.Throws<BusinessRuleException>(() => Opened(PublishedPlan(price: null))).Code);
        Assert.Equal("subscription.unknown_plan", Assert.Throws<BusinessRuleException>(() => Opened(SubscriptionPlan.Draft(Draft(), 1))).Code);
    }

    [Fact]
    public void The_bureau_service_needs_a_branch_and_matchmaker()
    {
        var plan = SubscriptionPlan.Draft(Draft("BUREAU_SERVICE", 999900, 180, PlanKind.BureauService), 1);
        plan.Publish(Now);

        Assert.Equal("subscription.bureau_required", Assert.Throws<BusinessRuleException>(() => PlanSubscription.Open(new SubscriptionOpening(Member, "SUB-1", Guid.NewGuid(), null), plan, Now)).Code);
    }

    [Fact]
    public void Activation_starts_the_term_and_records_the_change()
    {
        var subscription = Opened(PublishedPlan(days: 90));

        var change = subscription.Activate("payment_verified", Now.AddMinutes(5));
        Assert.Equal((PlanSubscriptionStatus.PendingPayment, PlanSubscriptionStatus.Active), (change.From, change.To));
        Assert.Equal(Now.AddMinutes(5).AddDays(90), subscription.EndsOn);
    }

    [Fact]
    public void Activating_twice_is_rejected()
    {
        var subscription = Active(PublishedPlan());

        Assert.Equal("subscription.invalid_transition", Assert.Throws<BusinessRuleException>(() => subscription.Activate("again", Now)).Code);
    }

    [Fact]
    public void A_term_ends_as_expired_or_as_cancelled_when_cancellation_was_scheduled()
    {
        var expiring = Active(PublishedPlan(days: 30));
        var cancelling = Active(PublishedPlan(days: 30));

        cancelling.ScheduleCancellation("moving on");
        Assert.Null(expiring.ExpireIfDue(Now.AddDays(29)));
        Assert.Equal(PlanSubscriptionStatus.Expired, expiring.ExpireIfDue(Now.AddDays(30))!.To);
        Assert.Equal(PlanSubscriptionStatus.Cancelled, cancelling.ExpireIfDue(Now.AddDays(30))!.To);
    }

    [Fact]
    public void A_subscription_without_an_end_cannot_be_cancelled_at_period_end()
    {
        var subscription = Active(PublishedPlan(price: 0, days: null));

        Assert.Throws<BusinessRuleException>(() => subscription.ScheduleCancellation("bye"));
    }

    [Fact]
    public void Payment_must_match_the_snapshot_amount_and_currency()
    {
        var subscription = Opened(PublishedPlan(price: 399900));

        Assert.True(subscription.MatchesPayment(399900, "inr"));
        Assert.False(subscription.MatchesPayment(100, "INR"));
        Assert.False(subscription.MatchesPayment(399900, "USD"));
    }
}
