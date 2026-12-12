namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public sealed record PluginRefundRequest(long? Amount, string? Reason);
