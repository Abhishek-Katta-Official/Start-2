using Matrimony.SharedKernel.Payments;
using Matrimony.Subscription.BusinessLogicServices.Mappers;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Rules;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public sealed class CheckoutStarter(SubscriptionActivator activator, IPaymentOrderService paymentOrders, SubscriptionCommitter committer)
{
    public async Task<PaymentCheckout?> StartAsync(PlanSubscription subscription, SubscriptionPlan plan, CancellationToken cancellationToken) =>
        plan.IsFree ? await ActivateFreeAsync(subscription, cancellationToken) : await OpenPaymentAsync(subscription, cancellationToken);

    private async Task<PaymentCheckout?> ActivateFreeAsync(PlanSubscription subscription, CancellationToken cancellationToken)
    {
        await activator.ActivateAsync(subscription, SubscriptionReasons.FreePlan, subscription.OwnerUserId, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return null;
    }

    private async Task<PaymentCheckout?> OpenPaymentAsync(PlanSubscription subscription, CancellationToken cancellationToken)
    {
        await committer.CommitAsync(cancellationToken);
        var checkout = await paymentOrders.CreateOrderAsync(subscription.MapToPaymentOrder(), cancellationToken);
        subscription.AttachPaymentOrder(checkout.PaymentOrderId);
        await committer.CommitAsync(cancellationToken);
        return checkout;
    }
}
