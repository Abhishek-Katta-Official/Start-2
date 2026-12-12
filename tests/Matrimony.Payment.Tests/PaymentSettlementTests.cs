using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Tests;

public sealed class PaymentSettlementTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    private static readonly Guid Requester = Guid.NewGuid();

    private static readonly Guid Approver = Guid.NewGuid();

    [Fact]
    public void A_refund_cannot_exceed_what_is_left_after_earlier_reservations()
    {
        var order = Captured();
        PaymentRefund.Request(order, Opening(600), Now);

        var error = Assert.Throws<BusinessRuleException>(() => PaymentRefund.Request(order, Opening(500), Now));
        Assert.Equal(("payment.refund_exceeds_balance", 400L), (error.Code, order.RefundableMinorUnits));
    }

    [Fact]
    public void The_requester_cannot_approve_their_own_refund()
    {
        var refund = PaymentRefund.Request(Captured(), Opening(100), Now);

        Assert.Equal("payment.same_person", Assert.Throws<BusinessRuleException>(() => refund.Approve(Requester, null, Now)).Code);
    }

    [Fact]
    public void Refunds_move_the_order_to_partially_refunded_then_refunded()
    {
        var order = Captured();
        Complete(order, 400);
        var partial = order.Status;
        Complete(order, 600);

        Assert.Equal((PaymentOrderStatus.PartiallyRefunded, PaymentOrderStatus.Refunded, 0L), (partial, order.Status, order.RefundableMinorUnits));
    }

    [Fact]
    public void Rejecting_a_refund_releases_the_reserved_amount()
    {
        var order = Captured();
        var refund = PaymentRefund.Request(order, Opening(700), Now);
        refund.Cancel(order, Approver, "Not eligible", Now);

        Assert.Equal((PaymentRefundStatus.Cancelled, 1000L), (refund.Status, order.RefundableMinorUnits));
    }

    [Fact]
    public void An_order_that_was_not_captured_cannot_be_refunded()
    {
        Assert.Equal("payment.invalid_transition", Assert.Throws<BusinessRuleException>(() => PaymentRefund.Request(Open(), Opening(100), Now)).Code);
    }

    [Fact]
    public void An_offline_payment_must_match_the_order_amount()
    {
        Assert.Equal("payment.amount_mismatch", Assert.Throws<BusinessRuleException>(() => OfflinePayment.Record(Open(), Offline(999), Requester, Now)).Code);
    }

    [Fact]
    public void Recording_an_offline_payment_holds_the_order_for_confirmation()
    {
        var order = Open();
        OfflinePayment.Record(order, Offline(1000), Requester, Now);

        Assert.Equal((PaymentOrderStatus.Pending, PaymentSettlementRules.OfflineGateway, Now.Add(PaymentSettlementRules.OfflineConfirmationWindow)), (order.Status, order.Gateway, order.ExpiresOn));
    }

    [Fact]
    public void The_person_who_recorded_an_offline_payment_cannot_confirm_it()
    {
        var payment = OfflinePayment.Record(Open(), Offline(1000), Requester, Now);

        Assert.Equal("payment.same_person", Assert.Throws<BusinessRuleException>(() => payment.Confirm(Requester, null, Now)).Code);
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, true)]
    [InlineData(false, false, false)]
    public void Staff_see_payments_only_inside_their_tenant_and_branch(bool isPlatformWide, bool sameBranch, bool expected)
    {
        var tenant = Guid.NewGuid();
        var branch = Guid.NewGuid();
        var scope = new PaymentScope(isPlatformWide, isPlatformWide ? [] : [tenant], isPlatformWide ? [] : [sameBranch ? branch : Guid.NewGuid()]);

        Assert.Equal(expected || isPlatformWide, PaymentSettlementRules.IsWithin(scope, tenant, branch));
    }

    private static void Complete(PaymentOrder order, long amount)
    {
        var refund = PaymentRefund.Request(order, Opening(amount), Now);
        refund.Approve(Approver, null, Now);
        refund.Submit();
        refund.Succeed(order, "rfnd_1", Now);
    }

    private static RefundOpening Opening(long amount) => new($"PAY-1-R{amount}", amount, "Member cancelled", Requester);

    private static OfflinePaymentDetails Offline(long amount) => new(OfflinePaymentMethod.Cash, "RCPT-17", amount, Now.AddHours(-1), null);

    private static PaymentOrder Open() =>
        PaymentOrder.Open(new PaymentOrderOpening("PAY-000001", "subscription", Guid.NewGuid(), Guid.NewGuid(), 1000, "INR", Guid.NewGuid().ToString()), Now);

    private static PaymentOrder Captured()
    {
        var order = Open();
        order.AttachGateway("Simulated", "sim_order_1");
        order.Capture("sim_pay_1", Now);
        return order;
    }
}
