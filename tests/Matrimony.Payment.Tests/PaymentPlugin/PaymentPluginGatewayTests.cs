using Matrimony.Integrations.Abstractions.Payments;

namespace Matrimony.Payment.Tests.PaymentPlugin;

public sealed class PaymentPluginGatewayTests
{
    private readonly PaymentPluginFixture fixture = new();

    [Fact]
    public async Task CreatesOrderAndCheckoutSession()
    {
        var order = await fixture.CreateGateway().CreateOrderAsync(new PaymentOrderRequest("PAY-1", 399900, "INR", string.Empty), CancellationToken.None);
        Assert.Equal(new PaymentOrder("PaymentPlugin", "ord_1", new Uri(StubPaymentPluginHandler.CheckoutUrl), PaymentStatus.Created), order);
        Assert.Equal(["/oauth/token", "/v1/orders", "/v1/orders/ord_1/checkout-sessions"], fixture.Handler.Requests.Select(request => request.Path));
    }

    [Fact]
    public async Task SendsBearerTokenAndStableIdempotencyKeys()
    {
        await fixture.CreateGateway().CreateOrderAsync(new PaymentOrderRequest("PAY-1", 399900, "INR", string.Empty), CancellationToken.None);
        var orderRequest = fixture.Handler.Requests[1];
        Assert.Equal(("Bearer token-1", "order-PAY-1"), (orderRequest.Authorization, orderRequest.IdempotencyKey));
        Assert.Contains("\"merchantOrderRef\":\"PAY-1\"", orderRequest.Body);
    }

    [Fact]
    public async Task SendsOurOrderNumberInTheReturnUrl()
    {
        await fixture.CreateGateway().CreateOrderAsync(new PaymentOrderRequest("PAY-1", 399900, "INR", string.Empty), CancellationToken.None);
        Assert.Contains("\"returnUrl\":\"http://localhost:8081/payments/return?order=PAY-1\"", fixture.Handler.Requests[2].Body);
    }

    [Fact]
    public async Task ReusesTheAccessTokenUntilItExpires()
    {
        var gateway = fixture.CreateGateway();
        await gateway.CreateOrderAsync(new PaymentOrderRequest("PAY-1", 399900, "INR", string.Empty), CancellationToken.None);
        await gateway.RefundAsync(new PaymentRefundRequest("ord_1", 100, "duplicate"), CancellationToken.None);
        Assert.Single(fixture.Handler.Requests, request => request.Path == "/oauth/token");
    }

    [Fact]
    public async Task RefundsThroughTheOrder()
    {
        var refund = await fixture.CreateGateway().RefundAsync(new PaymentRefundRequest("ord_1", 100, "duplicate"), CancellationToken.None);
        Assert.Equal(new PaymentRefund("rf_1", PaymentStatus.Created), refund);
        Assert.Equal("refund-ord_1-100", fixture.Handler.Requests.Last().IdempotencyKey);
    }
}
