namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public sealed record PluginCustomer(string? CustomerRef, string? Name, string? Email, string? Phone);
