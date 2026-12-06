using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Rules;

namespace Matrimony.Subscription.Infrastructure.Persistence.Seeds;

public sealed record SeededPlan(int Order, string Code, string Name, string Tagline, long? PriceMinorUnits, PlanKind Kind, int? DurationDays, List<string> Features, IReadOnlyList<string> FeatureCodes)
{
    public object ToPlanRow() =>
        new
        {
            Id = SubscriptionPlanSeed.PlanId(Order), Code, Version = 1, Status = PlanVersionStatus.Published, Name, Tagline,
            PriceLabel = PlanRules.LabelFor(PriceMinorUnits, PlanRules.RupeeCurrency), PriceMinorUnits, Currency = PlanRules.RupeeCurrency, TaxInclusive = true,
            Kind, DurationDays, SortOrder = Order, Features, PublishedOn = (DateTimeOffset?)SeedIdentifiers.SeededOn, RetiredOn = (DateTimeOffset?)null,
            CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false,
        };

    public IEnumerable<object> ToEntitlementRows() =>
        FeatureCodes.Select((code, index) => (object)new
        {
            Id = Guid.Parse($"0193a000-0000-7000-8000-0000000006{Order:D1}{index:D1}"), SubscriptionPlanId = SubscriptionPlanSeed.PlanId(Order), FeatureCode = code,
            Limit = (int?)null, ResetPeriod = EntitlementResetPeriod.None, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false,
        });
}
