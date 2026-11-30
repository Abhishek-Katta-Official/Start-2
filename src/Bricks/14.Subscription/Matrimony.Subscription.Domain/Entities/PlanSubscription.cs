using Matrimony.Subscription.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class PlanSubscription : Entity
{
    private PlanSubscription()
    {
    }

    public PlanSubscriptionStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static PlanSubscription Create() => new()
    {
        Status = PlanSubscriptionStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = PlanSubscriptionStatus.Active;

    public void Archive() => Status = PlanSubscriptionStatus.Archived;
}
