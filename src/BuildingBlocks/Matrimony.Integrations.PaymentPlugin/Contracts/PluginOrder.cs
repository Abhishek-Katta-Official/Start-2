namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public sealed record PluginOrder(string Id, string Status, long Amount, long AmountPaid, long AmountRefunded, string Currency, string MerchantOrderRef);
