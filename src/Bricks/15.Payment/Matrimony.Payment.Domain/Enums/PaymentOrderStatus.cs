namespace Matrimony.Payment.Domain.Enums;

public enum PaymentOrderStatus
{
    Created,
    Pending,
    Captured,
    Failed,
    Cancelled,
    Expired,
    PartiallyRefunded,
    Refunded
}
