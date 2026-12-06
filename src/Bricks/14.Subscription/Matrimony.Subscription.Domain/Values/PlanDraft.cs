using Matrimony.Subscription.Domain.Enums;

namespace Matrimony.Subscription.Domain.Values;

public sealed record PlanDraft(
    string Code,
    string Name,
    string Tagline,
    long? PriceMinorUnits,
    string Currency,
    bool TaxInclusive,
    PlanKind Kind,
    int? DurationDays,
    int SortOrder,
    IReadOnlyList<string> Features,
    IReadOnlyList<PlanEntitlementDraft> Entitlements);
