using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Tests;

public sealed class PaymentOrderTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0L, "INR", "key")]
    [InlineData(100L, "RUPEE", "key")]
    [InlineData(100L, "INR", "")]
    public void Invalid_amount_currency_or_key_is_rejected(long amount, string currency, string key)
    {
        Assert.Throws<BusinessRuleException>(() => Open(amount, currency, key));
    }

    [Fact]
    public void A_new_order_expires_after_the_checkout_lifetime()
    {
        var order = Open();

        Assert.Equal((PaymentOrderStatus.Created, Now.AddMinutes(30), "SUBSCRIPTION"), (order.Status, order.ExpiresOn, order.Purpose));
    }

    [Fact]
    public void Capturing_is_idempotent()
    {
        var order = Pending();

        Assert.True(order.Capture("pay_1", Now));
        Assert.False(order.Capture("pay_1", Now));
        Assert.Equal(PaymentOrderStatus.Captured, order.Status);
    }

    [Fact]
    public void A_late_failure_cannot_undo_a_capture()
    {
        var order = Pending();

        order.Capture("pay_1", Now);
        Assert.False(order.Fail(PaymentOrderStatus.Failed, "gateway_declined", Now));
        Assert.Equal(PaymentOrderStatus.Captured, order.Status);
    }

    [Fact]
    public void A_failed_order_cannot_be_captured_later()
    {
        var order = Pending();

        order.Fail(PaymentOrderStatus.Expired, "checkout_expired", Now);
        Assert.Throws<BusinessRuleException>(() => order.Capture("pay_1", Now));
    }

    [Fact]
    public void Amount_matching_ignores_currency_case()
    {
        Assert.True(Open().Matches(399900, "inr"));
        Assert.False(Open().Matches(399800, "INR"));
    }

    private static PaymentOrder Pending()
    {
        var order = Open();
        order.AttachGateway("Simulated", "sim_order_1");
        return order;
    }

    private static PaymentOrder Open(long amount = 399900, string currency = "INR", string key = "subscription:1") =>
        PaymentOrder.Open(new PaymentOrderOpening("PAY-000001", "subscription", Guid.NewGuid(), Guid.NewGuid(), amount, currency, key), Now);
}
