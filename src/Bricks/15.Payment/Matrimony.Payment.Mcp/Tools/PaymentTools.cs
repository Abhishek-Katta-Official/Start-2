using System.ComponentModel;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Payment.Mcp.Tools;

[McpServerToolType]
public sealed class PaymentTools(IPaymentTransactionService service)
{
    [McpServerTool(Name = "payment_list", ReadOnly = true)]
    [Description("Lists every payment transaction record in the Payment brick.")]
    public Task<IReadOnlyList<PaymentTransactionResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "payment_find", ReadOnly = true)]
    [Description("Finds one payment transaction record by its id.")]
    public Task<PaymentTransactionResponse?> FindAsync(
        [Description("The payment transaction id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "payment_create", Destructive = false)]
    [Description("Creates a new payment transaction record in the Pending status.")]
    public Task<PaymentTransactionResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "payment_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived payment transaction counts.")]
    public Task<PaymentTransactionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
