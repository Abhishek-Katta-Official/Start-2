using Matrimony.SharedKernel.Payments;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Mappers;

public static class PaymentCheckoutMapper
{
    public static SubscriptionCheckoutResponse MapToCheckout(this PlanSubscription subscription, PaymentCheckout? payment) =>
        new(subscription.MapToResponse(), payment is null ? null : new PaymentCheckoutResponse(payment.PaymentOrderId, payment.OrderNumber, payment.Status, payment.Gateway, payment.CheckoutUrl?.ToString()));

    public static PaymentOrderCommand MapToPaymentOrder(this PlanSubscription subscription) =>
        new(PaymentPurposes.Subscription, subscription.Id, subscription.OwnerUserId, subscription.PriceMinorUnits, subscription.Currency, $"subscription:{subscription.Id}");
}
