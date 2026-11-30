using Matrimony.Subscription.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class SubscriptionPlan : AuditableEntity
{
    public const string FreePlanCode = "FREE";

    private SubscriptionPlan()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Tagline { get; private set; } = string.Empty;

    public string PriceLabel { get; private set; } = string.Empty;

    public int? PriceInRupees { get; private set; }

    public PlanKind Kind { get; private set; }

    public int? DurationDays { get; private set; }

    public int SortOrder { get; private set; }

    public List<string> Features { get; private set; } = [];

    public List<string> FeatureCodes { get; private set; } = [];

    public bool Unlocks(string featureCode) => FeatureCodes.Contains(featureCode, StringComparer.OrdinalIgnoreCase);
}
