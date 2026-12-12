namespace Matrimony.Integrations.PaymentPlugin.Gateway;

public static class PaymentPluginPaths
{
    public const string Orders = "v1/orders";

    public static string CheckoutSessions(string orderId) => $"v1/orders/{Uri.EscapeDataString(orderId)}/checkout-sessions";

    public static string Refunds(string orderId) => $"v1/orders/{Uri.EscapeDataString(orderId)}/refunds";
}
