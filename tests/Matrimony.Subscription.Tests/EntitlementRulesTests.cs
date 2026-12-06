using Matrimony.SharedKernel.Subscriptions;
using Matrimony.Subscription.Domain.Rules;
using static Matrimony.Subscription.Tests.SubscriptionTestData;

namespace Matrimony.Subscription.Tests;

public sealed class EntitlementRulesTests
{
    [Fact]
    public void Features_from_several_plans_are_combined_and_unlimited_wins()
    {
        var basic = PublishedPlan("BASIC", 100, 30, Feature("ADVANCED_SEARCH"), Feature("SHORTLIST_ITEMS", 50));
        var bureau = PublishedPlan("BUREAU_SERVICE", 100, 30, Feature("SHORTLIST_ITEMS"), Feature("MATCHMAKER_ASSISTANCE"));

        var decisions = EntitlementRules.Combine([basic, bureau]);
        Assert.Equal(["ADVANCED_SEARCH", "MATCHMAKER_ASSISTANCE", "SHORTLIST_ITEMS"], decisions.Select(decision => decision.FeatureCode));
        Assert.Null(EntitlementRules.Find(decisions, "shortlist_items").Limit);
    }

    [Fact]
    public void The_highest_limit_wins_and_a_zero_limit_is_not_allowed()
    {
        var decisions = EntitlementRules.Combine([PublishedPlan("A", 1, 30, Feature("PHOTOS", 5), Feature("BOOST", 0)), PublishedPlan("B", 1, 30, Feature("PHOTOS", 10))]);

        Assert.Equal(10, EntitlementRules.Find(decisions, "PHOTOS").Limit);
        Assert.False(EntitlementRules.Find(decisions, "BOOST").IsAllowed);
    }

    [Fact]
    public void A_missing_feature_is_not_entitled()
    {
        var decision = EntitlementRules.Find([], "CHAT_ENABLED");

        Assert.Equal((false, EntitlementDecision.NotEntitledReason), (decision.IsAllowed, decision.ReasonCode));
    }
}
