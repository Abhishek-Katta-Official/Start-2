using System.ComponentModel;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Payment.Mcp.Tools;

[McpServerToolType]
public sealed class PaymentTools(IPaymentQueryService payments)
{
    [McpServerTool(Name = "payment_list_orders", ReadOnly = true)]
    [Description("Lists the most recent payment orders with number, purpose, amount in minor units, currency, status and gateway.")]
    public Task<IReadOnlyList<PaymentOrderResponse>> ListOrdersAsync(CancellationToken cancellationToken) =>
        payments.ListAsync(cancellationToken);

    [McpServerTool(Name = "payment_review_order", ReadOnly = true)]
    [Description("Shows one payment order with its transactions and the gateway webhooks received for it.")]
    public Task<PaymentOrderReviewResponse> ReviewOrderAsync([Description("The payment order id.")] Guid orderId, CancellationToken cancellationToken) =>
        payments.ReviewAsync(orderId, cancellationToken);

    [McpServerTool(Name = "payment_list_webhook_receipts", ReadOnly = true)]
    [Description("Lists the 100 most recent gateway webhooks with signature check, processing result and matched order.")]
    public Task<IReadOnlyList<PaymentWebhookReceiptResponse>> ListWebhookReceiptsAsync(CancellationToken cancellationToken) =>
        payments.ListWebhookReceiptsAsync(cancellationToken);

    [McpServerTool(Name = "payment_calculate_statistics", ReadOnly = true)]
    [Description("Counts all, captured, open and failed payment orders and the captured total in minor units.")]
    public Task<PaymentStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        payments.CalculateStatisticsAsync(cancellationToken);
}
