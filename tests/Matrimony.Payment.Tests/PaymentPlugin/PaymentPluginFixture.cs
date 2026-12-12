using Matrimony.Integrations.PaymentPlugin.Gateway;
using Matrimony.Integrations.PaymentPlugin.Http;
using Matrimony.Integrations.PaymentPlugin.Options;
using Matrimony.Integrations.PaymentPlugin.Webhooks;
using Microsoft.Extensions.Options;

namespace Matrimony.Payment.Tests.PaymentPlugin;

public sealed class PaymentPluginFixture
{
    public static readonly DateTimeOffset Now = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    public static readonly IOptions<PaymentPluginOptions> Options = Microsoft.Extensions.Options.Options.Create(new PaymentPluginOptions
    {
        ClientId = "client",
        ClientSecret = "secret",
        WebhookSecret = "whsec_test",
        ReturnUrl = "http://localhost:8081/payments/return",
    });

    public StubPaymentPluginHandler Handler { get; } = new();

    public PaymentPluginSignatureVerifier Verifier { get; } = new(Options, new FixedTimeProvider(Now));

    public PaymentPluginGateway CreateGateway()
    {
        var clients = new StubHttpClientFactory(Handler);
        var tokens = new PaymentPluginTokenProvider(clients, Options, new FixedTimeProvider(Now));
        return new PaymentPluginGateway(new PaymentPluginClient(clients, tokens), new PaymentPluginWebhookReader(Verifier), Options);
    }
}
