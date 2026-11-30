using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Admin.Tools;

/// <summary>
/// MCP tools for brick 19 - Admin (Trust & Platform).
/// Tools call into the Admin module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class AdminTools
{
    [McpServerTool(Name = "admin_status", ReadOnly = true)]
    [Description("Returns the status of the Admin module.")]
    public object Status() => new { module = "Admin", status = "ok" };
}
