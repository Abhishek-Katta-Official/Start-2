using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Identity.Tools;

/// <summary>
/// MCP tools for brick 01 - Identity (Identity & Member).
/// Tools call into the Identity module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class IdentityTools
{
    [McpServerTool(Name = "identity_status", ReadOnly = true)]
    [Description("Returns the status of the Identity module.")]
    public object Status() => new { module = "Identity", status = "ok" };
}
