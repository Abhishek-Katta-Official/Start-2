namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public sealed record PluginRefund(string Id, string OrderId, long Amount, string Status);
