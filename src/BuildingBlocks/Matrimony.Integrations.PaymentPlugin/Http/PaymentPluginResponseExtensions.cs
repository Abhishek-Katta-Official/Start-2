using System.Net.Http.Json;

namespace Matrimony.Integrations.PaymentPlugin.Http;

public static class PaymentPluginResponseExtensions
{
    public static async Task<TResponse> ReadAcceptedAsync<TResponse>(this HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode) throw new PaymentPluginException(response.StatusCode, await response.Content.ReadAsStringAsync(cancellationToken));
        var body = await response.Content.ReadFromJsonAsync<TResponse>(PaymentPluginJson.Options, cancellationToken);
        return body ?? throw new PaymentPluginException(response.StatusCode, "empty response body");
    }
}
