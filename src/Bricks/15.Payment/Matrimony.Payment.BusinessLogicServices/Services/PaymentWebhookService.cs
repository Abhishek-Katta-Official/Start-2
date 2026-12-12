using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Payment.BusinessLogicServices.Helpers;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Domain.Rules;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentWebhookService(
    IPaymentGateway gateway,
    IPaymentOrderRepository orders,
    IPaymentLedgerRepository ledger,
    WebhookJudge judge,
    PaymentOutcomeRecorder outcomes,
    PaymentCommitter committer,
    TimeProvider timeProvider) : IPaymentWebhookService
{
    public const string SignatureHeader = "X-Payment-Signature";

    public async Task<bool> ReceiveAsync(string provider, string payload, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken)
    {
        EnsureKnownGateway(provider);
        var result = gateway.ReadWebhook(new PaymentWebhook(payload, headers.GetValueOrDefault(SignatureHeader) ?? string.Empty, headers));
        var receipt = AddReceipt(result);
        await ApplyAsync(receipt, result, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return receipt.ProcessingStatus != WebhookProcessingStatus.Rejected;
    }

    private async Task ApplyAsync(PaymentWebhookReceipt receipt, PaymentWebhookResult result, CancellationToken cancellationToken)
    {
        var order = result.IsSignatureValid ? await orders.FindByGatewayOrderAsync(gateway.Name, result.GatewayOrderId, cancellationToken) : null;
        var verdict = await judge.JudgeAsync(receipt, result, order, cancellationToken);
        if (verdict.Status == WebhookProcessingStatus.Processed) outcomes.Apply(order!, result.Status, result.GatewayPaymentId);
        receipt.Complete(verdict.Status, order?.Id, verdict.FailureCode);
    }

    private PaymentWebhookReceipt AddReceipt(PaymentWebhookResult result)
    {
        var receipt = PaymentWebhookReceipt.Receive(gateway.Name, $"{gateway.Name}:{result.GatewayPaymentId}:{result.Status}", result.IsSignatureValid, timeProvider.GetUtcNow());
        ledger.AddReceipt(receipt);
        return receipt;
    }

    private void EnsureKnownGateway(string provider)
    {
        if (!string.Equals(provider, gateway.Name, StringComparison.OrdinalIgnoreCase)) throw PaymentErrors.NotFound();
    }
}
