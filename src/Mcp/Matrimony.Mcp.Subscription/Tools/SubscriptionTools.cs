using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Subscription.Tools;

/// <summary>
/// MCP tools for brick 14 - Subscription (Commerce).
/// Tools call into the Subscription module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class SubscriptionTools
{
    [McpServerTool(Name = "subscription_status", ReadOnly = true)]
    [Description("Returns the status of the Subscription module.")]
    public object Status() => new { module = "Subscription", status = "ok" };
}
