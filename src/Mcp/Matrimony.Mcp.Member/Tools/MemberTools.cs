using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Member.Tools;

/// <summary>
/// MCP tools for brick 02 - Member (Identity & Member).
/// Tools call into the Member module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class MemberTools
{
    [McpServerTool(Name = "member_status", ReadOnly = true)]
    [Description("Returns the status of the Member module.")]
    public object Status() => new { module = "Member", status = "ok" };
}
