using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.PaymentPlugin.Contracts;
using Matrimony.Integrations.PaymentPlugin.Options;

namespace Matrimony.Integrations.PaymentPlugin.Gateway;

public static class PaymentPluginMapper
{
    public static PluginCreateOrderRequest MapToCreateOrder(PaymentOrderRequest request, PaymentPluginOptions options) => new(
        request.Reference,
        request.AmountInPaise,
        request.Currency,
        $"Matrimony order {request.Reference}",
        string.IsNullOrWhiteSpace(request.CustomerPhone) ? null : new PluginCustomer(null, null, null, request.CustomerPhone),
        MapToReturnUrl(request, options),
        new Dictionary<string, string> { ["matrimonyOrder"] = request.Reference });

    public static PluginCheckoutSessionRequest MapToCheckoutSession(PaymentOrderRequest request, PaymentPluginOptions options) => new(MapToReturnUrl(request, options));

    public static string MapToReturnUrl(PaymentOrderRequest request, PaymentPluginOptions options) =>
        $"{options.ReturnUrl}{(options.ReturnUrl.Contains('?') ? '&' : '?')}order={Uri.EscapeDataString(request.Reference)}";

    public static PluginRefundRequest MapToRefund(PaymentRefundRequest request) => new(request.AmountInPaise, request.Reason);

    public static PaymentOrder MapToPaymentOrder(PluginOrder order, PluginCheckoutSession session) =>
        new(PaymentPluginGateway.ProviderName, order.Id, new Uri(session.CheckoutUrl), PaymentPluginStatusMapper.MapOrderStatus(order.Status));

    public static PaymentRefund MapToPaymentRefund(PluginRefund refund) =>
        new(refund.Id, PaymentPluginStatusMapper.MapRefundStatus(refund.Status));

    public static PaymentWebhookResult MapToWebhookResult(PluginWebhookEvent pluginEvent)
    {
        var status = PaymentPluginStatusMapper.MapEventType(pluginEvent.Type);
        return new PaymentWebhookResult(true, pluginEvent.OrderId, pluginEvent.OrderId, status,
            status == PaymentStatus.Captured ? pluginEvent.AmountPaid : null,
            status == PaymentStatus.Captured ? pluginEvent.Currency : null);
    }

    public static PaymentWebhookResult MapToRejectedWebhook() => new(false, string.Empty, string.Empty, PaymentStatus.Created);
}
