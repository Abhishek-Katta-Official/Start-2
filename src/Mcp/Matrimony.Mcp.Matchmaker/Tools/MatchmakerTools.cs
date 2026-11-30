using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Matchmaker.Tools;

/// <summary>
/// MCP tools for brick 12 - Matchmaker (Bureau Network).
/// Tools call into the Matchmaker module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class MatchmakerTools
{
    [McpServerTool(Name = "matchmaker_status", ReadOnly = true)]
    [Description("Returns the status of the Matchmaker module.")]
    public object Status() => new { module = "Matchmaker", status = "ok" };
}
