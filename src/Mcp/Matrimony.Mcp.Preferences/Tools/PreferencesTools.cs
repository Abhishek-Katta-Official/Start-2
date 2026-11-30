using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Preferences.Tools;

/// <summary>
/// MCP tools for brick 04 - Preferences (Identity & Member).
/// Tools call into the Preferences module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class PreferencesTools
{
    [McpServerTool(Name = "preferences_status", ReadOnly = true)]
    [Description("Returns the status of the Preferences module.")]
    public object Status() => new { module = "Preferences", status = "ok" };
}
