namespace Matrimony.Subscription.DTOs.Responses;

public sealed record SubscriptionPlanResponse(Guid Id, string Code, int Version, string Status, string Name, string Tagline, string PriceLabel, long? PriceMinorUnits, int? PriceInRupees, string Currency, bool TaxInclusive, bool IsSelfService, string Kind, int? DurationDays, IReadOnlyList<string> Features, IReadOnlyList<string> FeatureCodes, IReadOnlyList<PlanEntitlementResponse> Entitlements, DateTimeOffset? PublishedOn);
