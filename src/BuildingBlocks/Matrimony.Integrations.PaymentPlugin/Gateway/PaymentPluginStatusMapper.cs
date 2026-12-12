using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.PaymentPlugin.Contracts;

namespace Matrimony.Integrations.PaymentPlugin.Gateway;

public static class PaymentPluginStatusMapper
{
    public static PaymentStatus MapOrderStatus(string status) => status.ToUpperInvariant() switch
    {
        "PAID" => PaymentStatus.Captured,
        "PARTIALLY_REFUNDED" or "REFUNDED" => PaymentStatus.Refunded,
        "EXPIRED" or "CANCELLED" => PaymentStatus.Failed,
        _ => PaymentStatus.Created,
    };

    public static PaymentStatus MapEventType(string type) => type switch
    {
        PluginEventTypes.OrderPaid => PaymentStatus.Captured,
        PluginEventTypes.OrderExpired or PluginEventTypes.OrderCancelled => PaymentStatus.Failed,
        PluginEventTypes.RefundProcessed => PaymentStatus.Refunded,
        _ => PaymentStatus.Created,
    };

    public static PaymentStatus MapRefundStatus(string status) => status.ToUpperInvariant() switch
    {
        "PROCESSED" => PaymentStatus.Refunded,
        "FAILED" => PaymentStatus.Failed,
        _ => PaymentStatus.Created,
    };
}
