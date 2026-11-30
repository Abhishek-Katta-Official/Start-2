using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Notification.Tools;

/// <summary>
/// MCP tools for brick 18 - Notification (Trust & Platform).
/// Tools call into the Notification module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class NotificationTools
{
    [McpServerTool(Name = "notification_status", ReadOnly = true)]
    [Description("Returns the status of the Notification module.")]
    public object Status() => new { module = "Notification", status = "ok" };
}
