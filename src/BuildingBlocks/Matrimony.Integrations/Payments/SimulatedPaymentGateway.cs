using Matrimony.Integrations.Abstractions.Payments;

namespace Matrimony.Integrations.Payments;

public sealed class SimulatedPaymentGateway : IPaymentGateway
{
    public string Name => "Simulated";

    public Task<PaymentOrder> CreateOrderAsync(PaymentOrderRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(new PaymentOrder(Name, $"sim_order_{Guid.CreateVersion7():N}", null, PaymentStatus.Captured));

    public PaymentWebhookResult ReadWebhook(PaymentWebhook webhook) =>
        new(true, webhook.Payload, $"sim_pay_{Guid.CreateVersion7():N}", PaymentStatus.Captured);

    public Task<PaymentRefund> RefundAsync(PaymentRefundRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(new PaymentRefund($"sim_refund_{Guid.CreateVersion7():N}", PaymentStatus.Refunded));
}
