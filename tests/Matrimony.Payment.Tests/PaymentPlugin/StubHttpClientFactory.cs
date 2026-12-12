namespace Matrimony.Payment.Tests.PaymentPlugin;

public sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
{
    public HttpClient CreateClient(string name) =>
        new(handler, disposeHandler: false) { BaseAddress = new Uri("http://localhost:5080/") };
}
