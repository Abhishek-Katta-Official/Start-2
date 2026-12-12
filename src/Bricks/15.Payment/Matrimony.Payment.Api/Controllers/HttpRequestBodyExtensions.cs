using Microsoft.AspNetCore.Http;

namespace Matrimony.Payment.Api.Controllers;

public static class HttpRequestBodyExtensions
{
    public const int MaximumBodyLength = 64 * 1024;

    public static async Task<string> ReadBodyAsync(this HttpRequest request, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(request.Body);
        var body = await reader.ReadToEndAsync(cancellationToken);
        return body.Length <= MaximumBodyLength ? body : string.Empty;
    }
}
