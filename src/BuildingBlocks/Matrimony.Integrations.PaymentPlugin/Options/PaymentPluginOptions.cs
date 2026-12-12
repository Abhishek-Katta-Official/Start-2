namespace Matrimony.Integrations.PaymentPlugin.Options;

public sealed class PaymentPluginOptions
{
    public const string SectionName = "Integrations:PaymentPlugin";

    public string BaseUrl { get; set; } = "http://localhost:5080";

    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    public string WebhookSecret { get; set; } = string.Empty;

    public string ReturnUrl { get; set; } = "http://localhost:8081/payments/return";

    public int WebhookToleranceSeconds { get; set; } = 300;

    public int TimeoutSeconds { get; set; } = 15;
}
