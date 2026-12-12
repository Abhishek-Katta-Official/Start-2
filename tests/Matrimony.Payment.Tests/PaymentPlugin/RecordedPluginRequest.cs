namespace Matrimony.Payment.Tests.PaymentPlugin;

public sealed record RecordedPluginRequest(string Path, string? Authorization, string? IdempotencyKey, string Body);
