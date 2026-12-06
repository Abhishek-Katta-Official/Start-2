using Matrimony.SharedKernel.Subscriptions;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Values;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public sealed class SubscriptionRecorder(IPlanSubscriptionRepository subscriptions, ISubscriptionOutboxRepository outbox, TimeProvider timeProvider)
{
    public void RecordOpened(PlanSubscription subscription, Guid actorUserId)
    {
        subscriptions.AddHistory(SubscriptionStatusHistory.Record(subscription.Id, new SubscriptionStatusChange(null, subscription.Status, "requested"), actorUserId, timeProvider.GetUtcNow()));
        Raise(SubscriptionEventTypes.SubscriptionCreated, subscription);
    }

    public void Record(PlanSubscription subscription, SubscriptionStatusChange change, Guid? actorUserId)
    {
        subscriptions.AddHistory(SubscriptionStatusHistory.Record(subscription.Id, change, actorUserId, timeProvider.GetUtcNow()));
        if (EventFor(change.To) is { } eventType) Raise(eventType, subscription);
        if (change.To == PlanSubscriptionStatus.Active || change.From == PlanSubscriptionStatus.Active) Raise(SubscriptionEventTypes.EntitlementChanged, subscription);
    }

    public void RecordNote(PlanSubscription subscription, string note, Guid actorUserId) =>
        subscriptions.AddHistory(SubscriptionStatusHistory.Record(subscription.Id, new SubscriptionStatusChange(subscription.Status, subscription.Status, note.Length > 200 ? note[..200] : note), actorUserId, timeProvider.GetUtcNow()));

    private void Raise(string eventType, PlanSubscription subscription) =>
        outbox.Add(SubscriptionOutboxMessage.Create(eventType, subscription, timeProvider.GetUtcNow()));

    private static string? EventFor(PlanSubscriptionStatus status) =>
        status switch
        {
            PlanSubscriptionStatus.Active => SubscriptionEventTypes.SubscriptionActivated,
            PlanSubscriptionStatus.Cancelled => SubscriptionEventTypes.SubscriptionCancelled,
            PlanSubscriptionStatus.Expired => SubscriptionEventTypes.SubscriptionExpired,
            _ => null,
        };
}
