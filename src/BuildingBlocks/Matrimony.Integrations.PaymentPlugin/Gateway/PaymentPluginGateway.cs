using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.PaymentPlugin.Contracts;
using Matrimony.Integrations.PaymentPlugin.Http;
using Matrimony.Integrations.PaymentPlugin.Options;
using Matrimony.Integrations.PaymentPlugin.Webhooks;
using Microsoft.Extensions.Options;

namespace Matrimony.Integrations.PaymentPlugin.Gateway;

public sealed class PaymentPluginGateway(PaymentPluginClient client, PaymentPluginWebhookReader webhooks, IOptions<PaymentPluginOptions> options) : IPaymentGateway
{
    public const string ProviderName = "PaymentPlugin";

    public string Name => ProviderName;

    public async Task<PaymentOrder> CreateOrderAsync(PaymentOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await client.PostAsync<PluginOrder>(PaymentPluginPaths.Orders, PaymentPluginMapper.MapToCreateOrder(request, options.Value), $"order-{request.Reference}", cancellationToken);
        var session = await client.PostAsync<PluginCheckoutSession>(PaymentPluginPaths.CheckoutSessions(order.Id), PaymentPluginMapper.MapToCheckoutSession(request, options.Value), $"session-{request.Reference}", cancellationToken);
        return PaymentPluginMapper.MapToPaymentOrder(order, session);
    }

    public PaymentWebhookResult ReadWebhook(PaymentWebhook webhook) => webhooks.Read(webhook);

    public async Task<PaymentRefund> RefundAsync(PaymentRefundRequest request, CancellationToken cancellationToken)
    {
        var refund = await client.PostAsync<PluginRefund>(PaymentPluginPaths.Refunds(request.GatewayPaymentId), PaymentPluginMapper.MapToRefund(request), $"refund-{request.GatewayPaymentId}-{request.AmountInPaise}", cancellationToken);
        return PaymentPluginMapper.MapToPaymentRefund(refund);
    }
}
