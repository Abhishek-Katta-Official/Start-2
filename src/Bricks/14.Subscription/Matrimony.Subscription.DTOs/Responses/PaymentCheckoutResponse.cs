namespace Matrimony.Subscription.DTOs.Responses;

public sealed record PaymentCheckoutResponse(Guid PaymentOrderId, string OrderNumber, string Status, string Gateway, string? CheckoutUrl);
