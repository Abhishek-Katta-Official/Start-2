using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Crm.Tools;

/// <summary>
/// MCP tools for brick 13 - Crm (Bureau Network).
/// Tools call into the Crm module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class CrmTools
{
    [McpServerTool(Name = "crm_status", ReadOnly = true)]
    [Description("Returns the status of the Crm module.")]
    public object Status() => new { module = "Crm", status = "ok" };
}
