using Matrimony.Subscription.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class PlanSubscription : AuditableEntity
{
    private PlanSubscription()
    {
    }

    public PlanSubscriptionStatus Status { get; private set; }

    public static PlanSubscription Create() => new()
    {
        Status = PlanSubscriptionStatus.Pending
    };

    public void Activate() => Status = PlanSubscriptionStatus.Active;

    public void Archive() => Status = PlanSubscriptionStatus.Archived;
}
