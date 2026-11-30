namespace Matrimony.Subscription.DTOs.Responses;

public sealed record MySubscriptionsResponse(
    string EffectivePlanCode,
    PlanSubscriptionResponse? MembershipPlan,
    PlanSubscriptionResponse? BureauService,
    IReadOnlyList<string> FeatureCodes);
