namespace Matrimony.Subscription.DTOs.Requests;

public sealed record PlanDraftRequest(string Code, string Name, string Tagline, long? PriceMinorUnits, string? Currency, bool TaxInclusive, string Kind, int? DurationDays, int SortOrder, IReadOnlyList<string>? Features, IReadOnlyList<PlanEntitlementRequest>? Entitlements);
