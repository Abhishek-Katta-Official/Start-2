using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Values;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class SubscriptionStatusHistory : AuditableEntity
{
    private SubscriptionStatusHistory()
    {
    }

    public Guid SubscriptionId { get; private set; }

    public PlanSubscriptionStatus? FromStatus { get; private set; }

    public PlanSubscriptionStatus ToStatus { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public Guid? ActorUserId { get; private set; }

    public DateTimeOffset ChangedOn { get; private set; }

    public static SubscriptionStatusHistory Record(Guid subscriptionId, SubscriptionStatusChange change, Guid? actorUserId, DateTimeOffset now) =>
        new() { SubscriptionId = subscriptionId, FromStatus = change.From, ToStatus = change.To, Reason = change.Reason, ActorUserId = actorUserId, ChangedOn = now };
}
