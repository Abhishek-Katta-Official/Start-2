using System.Text.Json.Serialization;

namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public sealed record PluginTokenResponse(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("expires_in")] int ExpiresIn);
