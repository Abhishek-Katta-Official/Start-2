using Matrimony.SharedKernel.Subscriptions;
using Matrimony.Subscription.Domain.Entities;

namespace Matrimony.Subscription.Domain.Rules;

public static class EntitlementRules
{
    public static IReadOnlyList<EntitlementDecision> Combine(IEnumerable<SubscriptionPlan> activePlans) =>
        activePlans
            .SelectMany(plan => plan.Entitlements.Select(entitlement => (Plan: plan, Entitlement: entitlement)))
            .GroupBy(pair => pair.Entitlement.FeatureCode, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderBy(pair => pair.Entitlement.IsUnlimited ? 0 : 1).ThenByDescending(pair => pair.Entitlement.Limit).ThenBy(pair => pair.Plan.Code).First())
            .Select(pair => Decide(pair.Entitlement, pair.Plan.Code))
            .OrderBy(decision => decision.FeatureCode)
            .ToList();

    public static EntitlementDecision Find(IReadOnlyList<EntitlementDecision> decisions, string featureCode) =>
        decisions.FirstOrDefault(decision => string.Equals(decision.FeatureCode, featureCode, StringComparison.OrdinalIgnoreCase))
        ?? new EntitlementDecision(featureCode.ToUpperInvariant(), false, null, EntitlementDecision.NotEntitledReason, null);

    private static EntitlementDecision Decide(PlanEntitlement entitlement, string planCode) =>
        entitlement.Limit == 0
            ? new EntitlementDecision(entitlement.FeatureCode, false, 0, EntitlementDecision.NotEntitledReason, planCode)
            : new EntitlementDecision(entitlement.FeatureCode, true, entitlement.Limit, EntitlementDecision.AllowedReason, planCode);
}
