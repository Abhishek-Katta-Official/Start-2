using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Verification.Tools;

/// <summary>
/// MCP tools for brick 16 - Verification (Trust & Platform).
/// Tools call into the Verification module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class VerificationTools
{
    [McpServerTool(Name = "verification_status", ReadOnly = true)]
    [Description("Returns the status of the Verification module.")]
    public object Status() => new { module = "Verification", status = "ok" };
}
