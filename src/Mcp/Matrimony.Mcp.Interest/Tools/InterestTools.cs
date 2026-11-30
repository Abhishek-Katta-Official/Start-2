using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Interest.Tools;

/// <summary>
/// MCP tools for brick 07 - Interest (Engagement).
/// Tools call into the Interest module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class InterestTools
{
    [McpServerTool(Name = "interest_status", ReadOnly = true)]
    [Description("Returns the status of the Interest module.")]
    public object Status() => new { module = "Interest", status = "ok" };
}
