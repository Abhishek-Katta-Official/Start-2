using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Profile.Tools;

/// <summary>
/// MCP tools for brick 03 - Profile (Identity & Member).
/// Tools call into the Profile module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class ProfileTools
{
    [McpServerTool(Name = "profile_status", ReadOnly = true)]
    [Description("Returns the status of the Profile module.")]
    public object Status() => new { module = "Profile", status = "ok" };
}
