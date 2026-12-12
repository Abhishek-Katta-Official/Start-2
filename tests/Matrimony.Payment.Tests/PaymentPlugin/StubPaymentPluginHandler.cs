using System.Net;
using System.Text;

namespace Matrimony.Payment.Tests.PaymentPlugin;

public sealed class StubPaymentPluginHandler : HttpMessageHandler
{
    public const string CheckoutUrl = "http://localhost:5173/checkout/cs_1#t=secret";

    private static readonly Dictionary<string, string> Responses = new()
    {
        ["/oauth/token"] = """{"access_token":"token-1","token_type":"Bearer","expires_in":600}""",
        ["/v1/orders"] = """{"id":"ord_1","status":"CREATED","amount":399900,"amountPaid":0,"amountRefunded":0,"currency":"INR","merchantOrderRef":"PAY-1"}""",
        ["/v1/orders/ord_1/checkout-sessions"] = $$"""{"sessionId":"cs_1","checkoutUrl":"{{CheckoutUrl}}","clientToken":"cs_1.secret","expiresAt":"2026-12-12T10:30:00Z"}""",
        ["/v1/orders/ord_1/refunds"] = """{"id":"rf_1","orderId":"ord_1","amount":100,"status":"PENDING"}""",
    };

    public List<RecordedPluginRequest> Requests { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add(new RecordedPluginRequest(path, request.Headers.Authorization?.ToString(), request.Headers.TryGetValues("Idempotency-Key", out var keys) ? keys.Single() : null, body));
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Responses[path], Encoding.UTF8, "application/json") };
    }
}
