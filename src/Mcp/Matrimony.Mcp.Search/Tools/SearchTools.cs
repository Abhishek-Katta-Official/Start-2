using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Search.Tools;

/// <summary>
/// MCP tools for brick 05 - Search (Discovery & Matching).
/// Tools call into the Search module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class SearchTools
{
    [McpServerTool(Name = "search_status", ReadOnly = true)]
    [Description("Returns the status of the Search module.")]
    public object Status() => new { module = "Search", status = "ok" };
}
