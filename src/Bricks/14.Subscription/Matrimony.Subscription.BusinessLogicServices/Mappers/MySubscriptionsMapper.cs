using Matrimony.SharedKernel.Subscriptions;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Mappers;

public static class MySubscriptionsMapper
{
    public static MySubscriptionsResponse MapToSummary(this IReadOnlyList<PlanSubscription> owned, DateTimeOffset now, IReadOnlyList<EntitlementDecision> entitlements) =>
        new(
            owned.FindActive(PlanKind.MembershipPlan, now)?.PlanCode ?? SubscriptionPlan.FreePlanCode,
            owned.FindActive(PlanKind.MembershipPlan, now)?.MapToResponse(),
            owned.FindActive(PlanKind.BureauService, now)?.MapToResponse(),
            entitlements.Where(entitlement => entitlement.IsAllowed).Select(entitlement => entitlement.FeatureCode).ToList(),
            owned.Where(subscription => subscription.Status == PlanSubscriptionStatus.PendingPayment).Select(subscription => subscription.MapToResponse()).ToList());

    public static EntitlementResponse MapToResponse(this EntitlementDecision decision) =>
        new(decision.FeatureCode, decision.IsAllowed, decision.Limit, decision.ReasonCode, decision.PlanCode);

    private static PlanSubscription? FindActive(this IReadOnlyList<PlanSubscription> owned, PlanKind kind, DateTimeOffset now) =>
        owned.FirstOrDefault(subscription => subscription.Kind == kind && subscription.IsActiveOn(now));
}
