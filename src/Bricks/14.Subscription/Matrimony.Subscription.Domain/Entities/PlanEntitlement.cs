using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Values;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class PlanEntitlement : AuditableEntity
{
    private PlanEntitlement()
    {
    }

    public Guid SubscriptionPlanId { get; private set; }

    public string FeatureCode { get; private set; } = string.Empty;

    public int? Limit { get; private set; }

    public EntitlementResetPeriod ResetPeriod { get; private set; }

    public bool IsUnlimited => Limit is null;

    public static PlanEntitlement Create(Guid subscriptionPlanId, PlanEntitlementDraft draft) =>
        new() { SubscriptionPlanId = subscriptionPlanId, FeatureCode = draft.FeatureCode.Trim().ToUpperInvariant(), Limit = draft.Limit, ResetPeriod = draft.ResetPeriod };
}
