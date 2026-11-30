using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Branch.Tools;

/// <summary>
/// MCP tools for brick 11 - Branch (Bureau Network).
/// Tools call into the Branch module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class BranchTools
{
    [McpServerTool(Name = "branch_status", ReadOnly = true)]
    [Description("Returns the status of the Branch module.")]
    public object Status() => new { module = "Branch", status = "ok" };
}
