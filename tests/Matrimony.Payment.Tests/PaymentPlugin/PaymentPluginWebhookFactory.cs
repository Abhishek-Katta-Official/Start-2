using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.PaymentPlugin.Webhooks;

namespace Matrimony.Payment.Tests.PaymentPlugin;

public static class PaymentPluginWebhookFactory
{
    public static string CreatePayload(string type, string status, long amountPaid) =>
        "{\"id\":\"evt_1\",\"type\":\"" + type + "\",\"apiVersion\":\"2026-12-01\",\"tenantId\":\"t_1\",\"environment\":\"test\","
        + "\"data\":{\"object\":{\"id\":\"ord_1\",\"status\":\"" + status + "\",\"amount\":399900,\"amountPaid\":" + amountPaid + ",\"currency\":\"INR\"}}}";

    public static PaymentWebhook Sign(PaymentPluginSignatureVerifier verifier, string payload, DateTimeOffset sentAt)
    {
        var timestamp = sentAt.ToUnixTimeSeconds().ToString();
        return new PaymentWebhook(payload, string.Empty, new Dictionary<string, string>
        {
            ["pay-webhook-id"] = "evt_1",
            ["pay-webhook-timestamp"] = timestamp,
            ["pay-signature"] = "v1=stale," + verifier.Sign("evt_1", timestamp, payload),
        });
    }
}
