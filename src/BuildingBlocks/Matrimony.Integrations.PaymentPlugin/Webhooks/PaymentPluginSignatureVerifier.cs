using System.Security.Cryptography;
using System.Text;
using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.PaymentPlugin.Contracts;
using Matrimony.Integrations.PaymentPlugin.Options;
using Microsoft.Extensions.Options;

namespace Matrimony.Integrations.PaymentPlugin.Webhooks;

public sealed class PaymentPluginSignatureVerifier(IOptions<PaymentPluginOptions> options, TimeProvider timeProvider)
{
    private const string SignatureVersion = "v1=";

    public bool IsAuthentic(PaymentWebhook webhook)
    {
        var headers = new Dictionary<string, string>(webhook.Headers ?? new Dictionary<string, string>(), StringComparer.OrdinalIgnoreCase);
        var id = headers.GetValueOrDefault(PluginWebhookHeaders.Id);
        var timestamp = headers.GetValueOrDefault(PluginWebhookHeaders.Timestamp);
        var signatures = headers.GetValueOrDefault(PluginWebhookHeaders.Signature) ?? webhook.Signature;
        return id is not null && timestamp is not null && IsWithinTolerance(timestamp) && MatchesAny(signatures, Sign(id, timestamp, webhook.Payload));
    }

    public string Sign(string id, string timestamp, string payload) =>
        SignatureVersion + Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(options.Value.WebhookSecret), Encoding.UTF8.GetBytes($"{id}.{timestamp}.{payload}")));

    private bool IsWithinTolerance(string timestamp) =>
        long.TryParse(timestamp, out var seconds) && Math.Abs(timeProvider.GetUtcNow().ToUnixTimeSeconds() - seconds) <= options.Value.WebhookToleranceSeconds;

    private static bool MatchesAny(string signatures, string expected) =>
        signatures.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Any(candidate => CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(candidate), Encoding.UTF8.GetBytes(expected)));
}
