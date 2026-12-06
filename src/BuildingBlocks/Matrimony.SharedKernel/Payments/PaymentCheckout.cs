namespace Matrimony.SharedKernel.Payments;

public sealed record PaymentCheckout(Guid PaymentOrderId, string OrderNumber, string Status, string Gateway, Uri? CheckoutUrl);
