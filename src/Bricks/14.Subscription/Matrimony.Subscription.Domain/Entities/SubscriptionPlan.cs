using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.Domain.Values;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class SubscriptionPlan : AuditableEntity
{
    public const string FreePlanCode = "FREE";

    private readonly List<PlanEntitlement> _entitlements = [];

    private SubscriptionPlan()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public int Version { get; private set; }

    public PlanVersionStatus Status { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Tagline { get; private set; } = string.Empty;

    public string PriceLabel { get; private set; } = string.Empty;

    public long? PriceMinorUnits { get; private set; }

    public string Currency { get; private set; } = PlanRules.RupeeCurrency;

    public bool TaxInclusive { get; private set; }

    public PlanKind Kind { get; private set; }

    public int? DurationDays { get; private set; }

    public int SortOrder { get; private set; }

    public List<string> Features { get; private set; } = [];

    public DateTimeOffset? PublishedOn { get; private set; }

    public DateTimeOffset? RetiredOn { get; private set; }

    public IReadOnlyCollection<PlanEntitlement> Entitlements => _entitlements.AsReadOnly();

    public bool IsSelfService => PriceMinorUnits is not null;

    public bool IsFree => PriceMinorUnits == 0;

    public static SubscriptionPlan Draft(PlanDraft draft, int version)
    {
        PlanRules.EnsureValid(draft);
        var plan = new SubscriptionPlan { Code = draft.Code.Trim().ToUpperInvariant(), Version = version, Status = PlanVersionStatus.Draft };
        plan.Apply(draft);
        return plan;
    }

    public void Revise(PlanDraft draft)
    {
        if (!PlanRules.IsEditable(Status)) throw SubscriptionErrors.Invalid("plan_published", "A published plan version can't change; draft a new version instead.");
        PlanRules.EnsureValid(draft);
        Apply(draft);
    }

    public void Publish(DateTimeOffset now)
    {
        if (Status != PlanVersionStatus.Draft) throw SubscriptionErrors.Invalid("plan_published", "Only a draft plan version can be published.");
        (Status, PublishedOn) = (PlanVersionStatus.Published, now);
    }

    public void Retire(DateTimeOffset now)
    {
        if (Status != PlanVersionStatus.Published) throw SubscriptionErrors.Invalid("plan_not_published", "Only the published plan version can be retired.");
        (Status, RetiredOn) = (PlanVersionStatus.Retired, now);
    }

    public PlanEntitlement? FindEntitlement(string featureCode) =>
        _entitlements.FirstOrDefault(entitlement => string.Equals(entitlement.FeatureCode, featureCode, StringComparison.OrdinalIgnoreCase));

    public bool Unlocks(string featureCode) => FindEntitlement(featureCode) is not null;

    private void Apply(PlanDraft draft)
    {
        (Name, Tagline, Kind, DurationDays, SortOrder) = (draft.Name.Trim(), draft.Tagline.Trim(), draft.Kind, draft.DurationDays, draft.SortOrder);
        (PriceMinorUnits, Currency, TaxInclusive, PriceLabel) = (draft.PriceMinorUnits, draft.Currency.Trim().ToUpperInvariant(), draft.TaxInclusive, PlanRules.LabelFor(draft.PriceMinorUnits, draft.Currency.Trim().ToUpperInvariant()));
        Features = draft.Features.Select(feature => feature.Trim()).Where(feature => feature.Length > 0).ToList();
        _entitlements.Clear();
        _entitlements.AddRange(draft.Entitlements.Select(entitlement => PlanEntitlement.Create(Id, entitlement)));
    }
}
