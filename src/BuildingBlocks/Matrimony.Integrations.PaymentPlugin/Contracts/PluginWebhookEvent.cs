namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public sealed record PluginWebhookEvent(string EventId, string Type, string OrderId, long? AmountPaid, string? Currency);
