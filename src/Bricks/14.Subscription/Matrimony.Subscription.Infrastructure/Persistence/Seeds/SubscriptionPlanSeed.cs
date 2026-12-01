using Matrimony.Subscription.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.Infrastructure.Persistence.Seeds;

public static class SubscriptionPlanSeed
{
    public static object[] Create() =>
    [
        Seed(1, "FREE", "Free", "Explore", "₹0", 0, PlanKind.MembershipPlan, null, ["Basic profile", "Basic search"], []),
        Seed(2, "BASIC", "Basic", "Entry", "₹1,499", 1499, PlanKind.MembershipPlan, 90, ["Advanced search", "10 interests a day"], [FeatureCodes.AdvancedSearch]),
        Seed(3, "PREMIUM", "Premium", "Serious matchmaking", "₹3,999", 3999, PlanKind.MembershipPlan, 90, ["Chat", "Contact unlock", "More visibility"], [FeatureCodes.AdvancedSearch, FeatureCodes.ChatEnabled, FeatureCodes.ContactUnlock]),
        Seed(4, "ELITE", "Elite", "High-value matchmaking", "₹7,999", 7999, PlanKind.MembershipPlan, 180, ["Priority recommendations", "Profile boost"], [FeatureCodes.AdvancedSearch, FeatureCodes.ChatEnabled, FeatureCodes.ContactUnlock, FeatureCodes.PriorityRecommendations]),
        Seed(5, "LUXURY", "Luxury", "Concierge", "₹14,999", 14999, PlanKind.MembershipPlan, 180, ["Matchmaker assistance", "Family coordination"], [FeatureCodes.AdvancedSearch, FeatureCodes.ChatEnabled, FeatureCodes.ContactUnlock, FeatureCodes.PriorityRecommendations, FeatureCodes.MatchmakerAssistance]),
        Seed(6, "ULTRA_LUXURY", "Ultra Luxury", "Private service", "On request", null, PlanKind.MembershipPlan, 365, ["Dedicated relationship manager"], [FeatureCodes.AdvancedSearch, FeatureCodes.ChatEnabled, FeatureCodes.ContactUnlock, FeatureCodes.PriorityRecommendations, FeatureCodes.MatchmakerAssistance, FeatureCodes.ConciergeService]),
        Seed(7, "BUREAU_SERVICE", "Bureau Service", "Assisted matchmaking", "₹9,999", 9999, PlanKind.BureauService, 180, ["Personal matchmaker", "Profile verification", "Database search on your behalf"], [FeatureCodes.MatchmakerAssistance, FeatureCodes.AdvancedSearch])
    ];

    private static object Seed(int order, string code, string name, string tagline, string priceLabel, int? price, PlanKind kind, int? durationDays, List<string> features, List<string> featureCodes) => new
    {
        Id = Guid.Parse($"0193a000-0000-7000-8000-0000000005{order:D2}"),
        Code = code,
        Name = name,
        Tagline = tagline,
        PriceLabel = priceLabel,
        PriceInRupees = price,
        Kind = kind,
        DurationDays = durationDays,
        SortOrder = order,
        Features = features,
        FeatureCodes = featureCodes,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false,
    };
}
