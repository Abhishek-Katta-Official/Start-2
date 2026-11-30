using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Shortlist.Tools;

/// <summary>
/// MCP tools for brick 08 - Shortlist (Engagement).
/// Tools call into the Shortlist module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class ShortlistTools
{
    [McpServerTool(Name = "shortlist_status", ReadOnly = true)]
    [Description("Returns the status of the Shortlist module.")]
    public object Status() => new { module = "Shortlist", status = "ok" };
}
