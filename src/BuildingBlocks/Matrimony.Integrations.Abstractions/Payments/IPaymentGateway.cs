namespace Matrimony.Integrations.Abstractions.Payments;

public interface IPaymentGateway
{
    string Name { get; }

    Task<PaymentOrder> CreateOrderAsync(PaymentOrderRequest request, CancellationToken cancellationToken);

    PaymentWebhookResult ReadWebhook(PaymentWebhook webhook);

    Task<PaymentRefund> RefundAsync(PaymentRefundRequest request, CancellationToken cancellationToken);
}
