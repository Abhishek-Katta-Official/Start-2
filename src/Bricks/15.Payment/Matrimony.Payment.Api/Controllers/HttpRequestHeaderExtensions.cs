using Microsoft.AspNetCore.Http;

namespace Matrimony.Payment.Api.Controllers;

public static class HttpRequestHeaderExtensions
{
    public const int MaximumHeaderCount = 32;

    public static IReadOnlyDictionary<string, string> ReadWebhookHeaders(this HttpRequest request) =>
        request.Headers
            .Where(header => header.Key.StartsWith("X-Payment-", StringComparison.OrdinalIgnoreCase) || header.Key.StartsWith("Pay-", StringComparison.OrdinalIgnoreCase))
            .Take(MaximumHeaderCount)
            .ToDictionary(header => header.Key, header => header.Value.ToString(), StringComparer.OrdinalIgnoreCase);
}
