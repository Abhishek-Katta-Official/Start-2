namespace Matrimony.Payment.Domain.Enums;

public enum WebhookProcessingStatus
{
    Processed,
    Duplicate,
    Rejected,
    Unmatched
}
