namespace Matrimony.Integrations.PaymentPlugin.Http;

public sealed record PaymentPluginAccessToken(string Value, DateTimeOffset ExpiresAt);
