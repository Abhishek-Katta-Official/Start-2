using System.Net;

namespace Matrimony.Integrations.PaymentPlugin.Http;

public sealed class PaymentPluginException(HttpStatusCode statusCode, string problem)
    : Exception($"The payment plug-in answered {(int)statusCode}: {problem}")
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
