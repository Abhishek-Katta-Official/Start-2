using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.PaymentPlugin.Gateway;

namespace Matrimony.Integrations.PaymentPlugin.Webhooks;

public sealed class PaymentPluginWebhookReader(PaymentPluginSignatureVerifier verifier)
{
    public PaymentWebhookResult Read(PaymentWebhook webhook)
    {
        var pluginEvent = verifier.IsAuthentic(webhook) ? PaymentPluginEventParser.Parse(webhook.Payload) : null;
        return pluginEvent is null || pluginEvent.OrderId.Length == 0
            ? PaymentPluginMapper.MapToRejectedWebhook()
            : PaymentPluginMapper.MapToWebhookResult(pluginEvent);
    }
}
