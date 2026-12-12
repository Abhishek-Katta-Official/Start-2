using System.Text.Json;
using Matrimony.Integrations.PaymentPlugin.Contracts;

namespace Matrimony.Integrations.PaymentPlugin.Webhooks;

public static class PaymentPluginEventParser
{
    public static PluginWebhookEvent? Parse(string payload)
    {
        try
        {
            using var document = JsonDocument.Parse(payload);
            return ReadEvent(document.RootElement);
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return null;
        }
    }

    private static PluginWebhookEvent ReadEvent(JsonElement root)
    {
        var order = ReadOrder(root.GetProperty("data").GetProperty("object"));
        return new PluginWebhookEvent(
            root.GetProperty("id").GetString() ?? string.Empty,
            root.GetProperty("type").GetString() ?? string.Empty,
            order.GetProperty("id").GetString() ?? string.Empty,
            order.TryGetProperty("amountPaid", out var amountPaid) ? amountPaid.GetInt64() : null,
            order.TryGetProperty("currency", out var currency) ? currency.GetString() : null);
    }

    private static JsonElement ReadOrder(JsonElement eventObject) =>
        eventObject.TryGetProperty("order", out var order) ? order : eventObject;
}
