using System.Globalization;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Values;

namespace Matrimony.Subscription.Domain.Rules;

public static class PlanRules
{
    public const string RupeeCurrency = "INR";

    public const int MaximumDurationDays = 1095;

    public const int MaximumEntitlements = 40;

    private static readonly CultureInfo IndianCulture = CultureInfo.GetCultureInfo("en-IN");

    public static void EnsureValid(PlanDraft draft)
    {
        if (string.IsNullOrWhiteSpace(draft.Code) || draft.Code.Trim().Length > 32 || string.IsNullOrWhiteSpace(draft.Name) || draft.Name.Length > 64) throw SubscriptionErrors.Invalid("invalid_plan", "A plan needs a code of at most 32 characters and a name of at most 64.");
        EnsureTerms(draft);
        EnsureEntitlements(draft.Entitlements);
    }

    public static void EnsureTerms(PlanDraft draft)
    {
        if (draft.PriceMinorUnits is < 0 || draft.Currency.Trim().Length != 3) throw SubscriptionErrors.Invalid("invalid_price", "The price must be zero or more, in minor units, with a three-letter currency.");
        if (draft.DurationDays is < 1 or > MaximumDurationDays) throw SubscriptionErrors.Invalid("invalid_duration", $"A plan lasts 1 to {MaximumDurationDays} days or has no end.");
    }

    public static void EnsureEntitlements(IReadOnlyList<PlanEntitlementDraft> entitlements)
    {
        if (entitlements.Count > MaximumEntitlements || entitlements.Select(entitlement => entitlement.FeatureCode.Trim().ToUpperInvariant()).Distinct().Count() != entitlements.Count) throw SubscriptionErrors.Invalid("invalid_entitlements", "List each feature once.");
        if (entitlements.Any(entitlement => entitlement.Limit is < 0 || string.IsNullOrWhiteSpace(entitlement.FeatureCode))) throw SubscriptionErrors.Invalid("invalid_entitlements", "Each feature needs a code and a limit of zero or more.");
    }

    public static string LabelFor(long? priceMinorUnits, string currency) =>
        priceMinorUnits switch
        {
            null => "On request",
            0 => currency == RupeeCurrency ? "₹0" : $"{currency} 0",
            { } price when currency == RupeeCurrency => "₹" + (price / 100m).ToString("#,##0.##", IndianCulture),
            { } price => $"{currency} {price / 100m:0.00}",
        };

    public static bool IsEditable(PlanVersionStatus status) => status == PlanVersionStatus.Draft;
}
