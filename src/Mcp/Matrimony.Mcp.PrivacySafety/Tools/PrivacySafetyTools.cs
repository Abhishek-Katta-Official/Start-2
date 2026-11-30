using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.PrivacySafety.Tools;

/// <summary>
/// MCP tools for brick 17 - PrivacySafety (Trust & Platform).
/// Tools call into the PrivacySafety module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class PrivacySafetyTools
{
    [McpServerTool(Name = "privacy_safety_status", ReadOnly = true)]
    [Description("Returns the status of the PrivacySafety module.")]
    public object Status() => new { module = "PrivacySafety", status = "ok" };
}
