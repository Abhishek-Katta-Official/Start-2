using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Mappers;

public static class MySubscriptionsMapper
{
    public static MySubscriptionsResponse MapToSummary(this IReadOnlyList<PlanSubscription> active, IReadOnlyList<SubscriptionPlan> catalogue) =>
        new(
            active.FindKind(PlanKind.MembershipPlan)?.PlanCode ?? SubscriptionPlan.FreePlanCode,
            active.FindKind(PlanKind.MembershipPlan)?.MapToResponse(),
            active.FindKind(PlanKind.BureauService)?.MapToResponse(),
            active.ListFeatureCodes(catalogue));

    private static PlanSubscription? FindKind(this IReadOnlyList<PlanSubscription> active, PlanKind kind) =>
        active.FirstOrDefault(subscription => subscription.Kind == kind);

    private static IReadOnlyList<string> ListFeatureCodes(this IReadOnlyList<PlanSubscription> active, IReadOnlyList<SubscriptionPlan> catalogue) =>
        active
            .SelectMany(subscription => catalogue.FirstOrDefault(plan => plan.Code == subscription.PlanCode)?.FeatureCodes ?? [])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}
