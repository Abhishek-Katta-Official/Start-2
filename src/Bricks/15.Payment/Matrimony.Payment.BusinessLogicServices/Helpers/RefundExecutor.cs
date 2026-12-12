using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Payment.Domain.Rules;
using GatewayRefund = Matrimony.Integrations.Abstractions.Payments.PaymentRefund;
using PaymentOrder = Matrimony.Payment.Domain.Entities.PaymentOrder;
using PaymentRefund = Matrimony.Payment.Domain.Entities.PaymentRefund;

namespace Matrimony.Payment.BusinessLogicServices.Helpers;

public sealed class RefundExecutor(IPaymentGateway gateway, PaymentOutcomeRecorder recorder, PaymentCommitter committer, TimeProvider timeProvider)
{
    public const string OfflineRefundReference = "OFFLINE-REFUND";

    public const string GatewayRefundFailed = "gateway_refund_failed";

    public async Task ExecuteAsync(PaymentOrder order, PaymentRefund refund, CancellationToken cancellationToken)
    {
        EnsureSameGateway(order);
        refund.Submit();
        await committer.CommitAsync(cancellationToken);
        var outcome = order.IsOffline ? new GatewayRefund(OfflineRefundReference, PaymentStatus.Refunded) : await gateway.RefundAsync(new PaymentRefundRequest(order.GatewayPaymentReference ?? string.Empty, refund.AmountMinorUnits, refund.Reason), cancellationToken);
        Apply(order, refund, outcome);
        await committer.CommitAsync(cancellationToken);
    }

    private void Apply(PaymentOrder order, PaymentRefund refund, GatewayRefund outcome)
    {
        if (outcome.Status == PaymentStatus.Refunded) refund.Succeed(order, outcome.GatewayRefundId, timeProvider.GetUtcNow());
        else if (outcome.Status == PaymentStatus.Failed) refund.Fail(order, GatewayRefundFailed, timeProvider.GetUtcNow());
        if (outcome.Status is PaymentStatus.Refunded or PaymentStatus.Failed) recorder.RecordRefund(order, refund);
    }

    private void EnsureSameGateway(PaymentOrder order)
    {
        if (!order.IsOffline && !string.Equals(order.Gateway, gateway.Name, StringComparison.OrdinalIgnoreCase)) throw PaymentErrors.Conflict($"This payment was taken through {order.Gateway}, which is not the gateway in use now. Refund it from that gateway's dashboard.");
    }
}
