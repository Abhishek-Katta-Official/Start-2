using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Matching.Tools;

/// <summary>
/// MCP tools for brick 06 - Matching (Discovery & Matching).
/// Tools call into the Matching module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class MatchingTools
{
    [McpServerTool(Name = "matching_status", ReadOnly = true)]
    [Description("Returns the status of the Matching module.")]
    public object Status() => new { module = "Matching", status = "ok" };
}
