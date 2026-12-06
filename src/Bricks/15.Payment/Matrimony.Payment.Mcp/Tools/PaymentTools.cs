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

    [McpServerTool(Name = "payment_calculate_statistics", ReadOnly = true)]
    [Description("Counts all, captured, open and failed payment orders and the captured total in minor units.")]
    public Task<PaymentStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        payments.CalculateStatisticsAsync(cancellationToken);
}
