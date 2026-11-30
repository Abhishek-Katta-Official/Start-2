using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Payment.Tools;

/// <summary>
/// MCP tools for brick 15 - Payment (Commerce).
/// Tools call into the Payment module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class PaymentTools
{
    [McpServerTool(Name = "payment_status", ReadOnly = true)]
    [Description("Returns the status of the Payment module.")]
    public object Status() => new { module = "Payment", status = "ok" };
}
