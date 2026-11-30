namespace Matrimony.Subscription.DTOs.Responses;

public sealed record SubscriptionPlanResponse(
    string Code,
    string Name,
    string Tagline,
    string PriceLabel,
    int? PriceInRupees,
    string Kind,
    int? DurationDays,
    IReadOnlyList<string> Features,
    IReadOnlyList<string> FeatureCodes);
