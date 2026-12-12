using Microsoft.Extensions.Options;

namespace Matrimony.Integrations.PaymentPlugin.Options;

public sealed class PaymentPluginOptionsValidator : IValidateOptions<PaymentPluginOptions>
{
    public ValidateOptionsResult Validate(string? name, PaymentPluginOptions options)
    {
        var missing = new[]
        {
            (Key: nameof(options.BaseUrl), Value: options.BaseUrl),
            (Key: nameof(options.ClientId), Value: options.ClientId),
            (Key: nameof(options.ClientSecret), Value: options.ClientSecret),
            (Key: nameof(options.WebhookSecret), Value: options.WebhookSecret),
            (Key: nameof(options.ReturnUrl), Value: options.ReturnUrl),
        }.Where(setting => string.IsNullOrWhiteSpace(setting.Value)).Select(setting => $"{PaymentPluginOptions.SectionName}:{setting.Key}").ToArray();
        return missing.Length == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail($"Set {string.Join(", ", missing)} in environment variables or user secrets.");
    }
}
