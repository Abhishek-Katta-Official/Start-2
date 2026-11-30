using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Reporting.Tools;

/// <summary>
/// MCP tools for brick 20 - Reporting (Trust & Platform).
/// Tools call into the Reporting module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class ReportingTools
{
    [McpServerTool(Name = "reporting_status", ReadOnly = true)]
    [Description("Returns the status of the Reporting module.")]
    public object Status() => new { module = "Reporting", status = "ok" };
}
