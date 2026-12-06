namespace Matrimony.Subscription.DTOs.Responses;

public sealed record SubscriptionCheckoutResponse(PlanSubscriptionResponse Subscription, PaymentCheckoutResponse? Payment);
