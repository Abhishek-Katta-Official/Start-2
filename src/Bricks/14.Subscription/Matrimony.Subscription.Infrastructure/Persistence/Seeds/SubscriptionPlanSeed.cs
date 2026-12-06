using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Enums;

namespace Matrimony.Subscription.Infrastructure.Persistence.Seeds;

public static class SubscriptionPlanSeed
{
    public static readonly IReadOnlyList<SeededPlan> Plans =
    [
        new(1, "FREE", "Free", "Explore", 0, PlanKind.MembershipPlan, null, ["Basic profile", "Basic search"], []),
        new(2, "BASIC", "Basic", "Entry", 149900, PlanKind.MembershipPlan, 90, ["Advanced search", "10 interests a day"], [FeatureCodes.AdvancedSearch]),
        new(3, "PREMIUM", "Premium", "Serious matchmaking", 399900, PlanKind.MembershipPlan, 90, ["Chat", "Contact unlock", "More visibility"], [FeatureCodes.AdvancedSearch, FeatureCodes.ChatEnabled, FeatureCodes.ContactUnlock]),
        new(4, "ELITE", "Elite", "High-value matchmaking", 799900, PlanKind.MembershipPlan, 180, ["Priority recommendations", "Profile boost"], [FeatureCodes.AdvancedSearch, FeatureCodes.ChatEnabled, FeatureCodes.ContactUnlock, FeatureCodes.PriorityRecommendations]),
        new(5, "LUXURY", "Luxury", "Concierge", 1499900, PlanKind.MembershipPlan, 180, ["Matchmaker assistance", "Family coordination"], [FeatureCodes.AdvancedSearch, FeatureCodes.ChatEnabled, FeatureCodes.ContactUnlock, FeatureCodes.PriorityRecommendations, FeatureCodes.MatchmakerAssistance]),
        new(6, "ULTRA_LUXURY", "Ultra Luxury", "Private service", null, PlanKind.MembershipPlan, 365, ["Dedicated relationship manager"], [FeatureCodes.AdvancedSearch, FeatureCodes.ChatEnabled, FeatureCodes.ContactUnlock, FeatureCodes.PriorityRecommendations, FeatureCodes.MatchmakerAssistance, FeatureCodes.ConciergeService]),
        new(7, "BUREAU_SERVICE", "Bureau Service", "Assisted matchmaking", 999900, PlanKind.BureauService, 180, ["Personal matchmaker", "Profile verification", "Database search on your behalf"], [FeatureCodes.MatchmakerAssistance, FeatureCodes.AdvancedSearch]),
    ];

    public static object[] CreatePlans() => Plans.Select(plan => plan.ToPlanRow()).ToArray();

    public static object[] CreateEntitlements() => Plans.SelectMany(plan => plan.ToEntitlementRows()).ToArray();

    public static Guid PlanId(int order) => Guid.Parse($"0193a000-0000-7000-8000-0000000005{order:D2}");

}
