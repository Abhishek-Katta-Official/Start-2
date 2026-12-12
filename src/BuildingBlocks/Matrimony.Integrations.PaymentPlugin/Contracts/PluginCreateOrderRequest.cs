namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public sealed record PluginCreateOrderRequest(
    string MerchantOrderRef,
    long Amount,
    string Currency,
    string? Description,
    PluginCustomer? Customer,
    string? ReturnUrl,
    Dictionary<string, string>? Metadata);
