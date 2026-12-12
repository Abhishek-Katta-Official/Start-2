using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.PaymentPlugin.Webhooks;

namespace Matrimony.Payment.Tests.PaymentPlugin;

public sealed class PaymentPluginWebhookReaderTests
{
    private readonly PaymentPluginFixture fixture = new();

    [Fact]
    public void ReadsSignedOrderPaidEventAsCapturedWithAmount()
    {
        var webhook = PaymentPluginWebhookFactory.Sign(fixture.Verifier, PaymentPluginWebhookFactory.CreatePayload("order.paid", "PAID", 399900), PaymentPluginFixture.Now);
        var result = new PaymentPluginWebhookReader(fixture.Verifier).Read(webhook);
        Assert.Equal(new PaymentWebhookResult(true, "ord_1", "ord_1", PaymentStatus.Captured, 399900, "INR"), result);
    }

    [Fact]
    public void RejectsTamperedPayload()
    {
        var webhook = PaymentPluginWebhookFactory.Sign(fixture.Verifier, PaymentPluginWebhookFactory.CreatePayload("order.paid", "PAID", 399900), PaymentPluginFixture.Now);
        var result = new PaymentPluginWebhookReader(fixture.Verifier).Read(webhook with { Payload = webhook.Payload.Replace("399900", "1") });
        Assert.False(result.IsSignatureValid);
    }

    [Fact]
    public void RejectsEventOutsideTheReplayWindow()
    {
        var webhook = PaymentPluginWebhookFactory.Sign(fixture.Verifier, PaymentPluginWebhookFactory.CreatePayload("order.paid", "PAID", 399900), PaymentPluginFixture.Now.AddMinutes(-6));
        Assert.False(new PaymentPluginWebhookReader(fixture.Verifier).Read(webhook).IsSignatureValid);
    }

    [Fact]
    public void ReadsExpiredOrderAsFailedWithoutAmountCheck()
    {
        var webhook = PaymentPluginWebhookFactory.Sign(fixture.Verifier, PaymentPluginWebhookFactory.CreatePayload("order.expired", "EXPIRED", 0), PaymentPluginFixture.Now);
        var result = new PaymentPluginWebhookReader(fixture.Verifier).Read(webhook);
        Assert.Equal(new PaymentWebhookResult(true, "ord_1", "ord_1", PaymentStatus.Failed), result);
    }

    [Fact]
    public void TreatsInformationalEventsAsNotFinal()
    {
        var webhook = PaymentPluginWebhookFactory.Sign(fixture.Verifier, PaymentPluginWebhookFactory.CreatePayload("payment.failed", "PENDING", 0), PaymentPluginFixture.Now);
        Assert.Equal(PaymentStatus.Created, new PaymentPluginWebhookReader(fixture.Verifier).Read(webhook).Status);
    }
}
