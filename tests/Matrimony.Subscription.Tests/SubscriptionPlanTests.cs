using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Rules;
using static Matrimony.Subscription.Tests.SubscriptionTestData;

namespace Matrimony.Subscription.Tests;

public sealed class SubscriptionPlanTests
{
    [Fact]
    public void A_draft_takes_a_normalized_code_and_a_price_label_in_rupees()
    {
        var plan = SubscriptionPlan.Draft(Draft("premium", 149900), 2);

        Assert.Equal(("PREMIUM", 2, PlanVersionStatus.Draft, "₹1,499"), (plan.Code, plan.Version, plan.Status, plan.PriceLabel));
    }

    [Fact]
    public void A_published_version_can_no_longer_change()
    {
        var plan = PublishedPlan();

        Assert.Equal("subscription.plan_published", Assert.Throws<BusinessRuleException>(() => plan.Revise(Draft(price: 1))).Code);
        Assert.Equal(399900, plan.PriceMinorUnits);
    }

    [Fact]
    public void Publishing_twice_or_retiring_a_draft_is_rejected()
    {
        var plan = PublishedPlan();

        Assert.Throws<BusinessRuleException>(() => plan.Publish(Now));
        Assert.Throws<BusinessRuleException>(() => SubscriptionPlan.Draft(Draft(), 2).Retire(Now));
    }

    [Theory]
    [InlineData(-1L, 90)]
    [InlineData(100L, 0)]
    [InlineData(100L, 2000)]
    public void Invalid_price_or_duration_is_rejected(long price, int days)
    {
        Assert.Throws<BusinessRuleException>(() => SubscriptionPlan.Draft(Draft(price: price, days: days), 1));
    }

    [Fact]
    public void A_feature_can_be_listed_only_once()
    {
        Assert.Equal("subscription.invalid_entitlements", Assert.Throws<BusinessRuleException>(() => SubscriptionPlan.Draft(Draft(entitlements: [Feature("CHAT_ENABLED"), Feature("chat_enabled")]), 1)).Code);
    }

    [Theory]
    [InlineData(null, "On request")]
    [InlineData(0L, "₹0")]
    [InlineData(1499900L, "₹14,999")]
    public void Price_labels_are_derived_from_minor_units(long? price, string label)
    {
        Assert.Equal(label, PlanRules.LabelFor(price, PlanRules.RupeeCurrency));
    }
}
