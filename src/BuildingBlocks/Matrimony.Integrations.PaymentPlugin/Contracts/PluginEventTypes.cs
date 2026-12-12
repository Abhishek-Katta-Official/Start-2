namespace Matrimony.Integrations.PaymentPlugin.Contracts;

public static class PluginEventTypes
{
    public const string OrderPaid = "order.paid";

    public const string OrderExpired = "order.expired";

    public const string OrderCancelled = "order.cancelled";

    public const string RefundProcessed = "refund.processed";
}
