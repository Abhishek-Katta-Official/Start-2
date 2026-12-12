namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public sealed record PluginCheckoutSession(string SessionId, string CheckoutUrl, string ClientToken, DateTimeOffset ExpiresAt);
