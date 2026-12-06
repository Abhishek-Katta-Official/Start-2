using Matrimony.SharedKernel.Payments;
using Matrimony.Subscription.BusinessLogicServices.Helpers;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Rules;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class SubscriptionPaymentSubscriber(IPlanSubscriptionRepository subscriptions, SubscriptionActivator activator, SubscriptionRecorder recorder, SubscriptionCommitter committer, TimeProvider timeProvider) : IPaymentEventSubscriber
{
    public async Task HandleAsync(PaymentEventEnvelope paymentEvent, CancellationToken cancellationToken)
    {
        if (paymentEvent.Purpose != PaymentPurposes.Subscription) return;
        var subscription = await subscriptions.FindAsync(paymentEvent.BusinessReferenceId, cancellationToken);
        if (subscription is null || subscription.Status != PlanSubscriptionStatus.PendingPayment) return;
        await ApplyAsync(subscription, paymentEvent, cancellationToken);
        await committer.CommitAsync(cancellationToken);
    }

    private async Task ApplyAsync(PlanSubscription subscription, PaymentEventEnvelope paymentEvent, CancellationToken cancellationToken)
    {
        if (paymentEvent.EventType == PaymentEventTypes.PaymentSucceeded && subscription.MatchesPayment(paymentEvent.AmountMinorUnits, paymentEvent.Currency)) await activator.ActivateAsync(subscription, SubscriptionReasons.PaymentVerified, null, cancellationToken);
        else if (paymentEvent.EventType == PaymentEventTypes.PaymentSucceeded) recorder.RecordNote(subscription, $"payment_amount_mismatch: {paymentEvent.PaymentOrderId}", subscription.OwnerUserId);
        else if (paymentEvent.EventType == PaymentEventTypes.PaymentFailed) recorder.Record(subscription, subscription.Cancel(SubscriptionReasons.PaymentFailed, timeProvider.GetUtcNow()), null);
    }
}
