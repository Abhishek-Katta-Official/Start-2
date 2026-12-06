using Matrimony.Payment.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Entities;

public sealed class PaymentWebhookReceipt : AuditableEntity
{
    private PaymentWebhookReceipt()
    {
    }

    public string Gateway { get; private set; } = string.Empty;

    public string DeduplicationKey { get; private set; } = string.Empty;

    public bool IsSignatureValid { get; private set; }

    public WebhookProcessingStatus ProcessingStatus { get; private set; }

    public string? FailureCode { get; private set; }

    public Guid? PaymentOrderId { get; private set; }

    public DateTimeOffset ReceivedOn { get; private set; }

    public static PaymentWebhookReceipt Receive(string gateway, string deduplicationKey, bool isSignatureValid, DateTimeOffset now) =>
        new() { Gateway = gateway, DeduplicationKey = deduplicationKey, IsSignatureValid = isSignatureValid, ProcessingStatus = WebhookProcessingStatus.Rejected, ReceivedOn = now };

    public void Complete(WebhookProcessingStatus status, Guid? paymentOrderId, string? failureCode) => (ProcessingStatus, PaymentOrderId, FailureCode) = (status, paymentOrderId, failureCode);
}
