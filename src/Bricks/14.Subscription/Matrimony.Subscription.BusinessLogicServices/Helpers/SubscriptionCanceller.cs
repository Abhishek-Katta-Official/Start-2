using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.DTOs.Requests;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public sealed class SubscriptionCanceller(SubscriptionRecorder recorder, TimeProvider timeProvider)
{
    public void Cancel(PlanSubscription subscription, CancelSubscriptionRequest request, Guid actorUserId, string fallbackReason)
    {
        var reason = SubscriptionRules.ReadReason(request.Reason, fallbackReason);
        if (request.AtPeriodEnd) ScheduleAtPeriodEnd(subscription, reason, actorUserId);
        else recorder.Record(subscription, subscription.Cancel(reason, timeProvider.GetUtcNow()), actorUserId);
    }

    private void ScheduleAtPeriodEnd(PlanSubscription subscription, string reason, Guid actorUserId)
    {
        subscription.ScheduleCancellation(reason);
        recorder.RecordNote(subscription, $"{SubscriptionReasons.CancelledAtPeriodEnd}: {reason}", actorUserId);
    }
}
