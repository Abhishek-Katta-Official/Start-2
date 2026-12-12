using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Matrimony.Integrations.PaymentPlugin.Options;

namespace Matrimony.Integrations.PaymentPlugin.Http;

public static class PaymentPluginRequests
{
    public const string ClientName = "PaymentPlugin";

    public const string IdempotencyHeader = "Idempotency-Key";

    public static HttpRequestMessage CreateTokenRequest(PaymentPluginOptions options) =>
        new(HttpMethod.Post, "oauth/token")
        {
            Headers = { Authorization = new AuthenticationHeaderValue("Basic", EncodeClientCredentials(options)) },
            Content = new FormUrlEncodedContent([new KeyValuePair<string, string>("grant_type", "client_credentials")]),
        };

    public static HttpRequestMessage CreateJsonPost(string path, object body, string idempotencyKey, string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body, body.GetType(), options: PaymentPluginJson.Options) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Headers.Add(IdempotencyHeader, idempotencyKey);
        return request;
    }

    private static string EncodeClientCredentials(PaymentPluginOptions options) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.ClientId}:{options.ClientSecret}"));
}
