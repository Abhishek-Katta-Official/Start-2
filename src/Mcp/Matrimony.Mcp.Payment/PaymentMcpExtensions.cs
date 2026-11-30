using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Payment.Tools;

namespace Matrimony.Mcp.Payment;

public static class PaymentMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Payment brick.</summary>
    public static IMcpServerBuilder AddPaymentTools(this IMcpServerBuilder builder) =>
        builder.WithTools<PaymentTools>();
}
