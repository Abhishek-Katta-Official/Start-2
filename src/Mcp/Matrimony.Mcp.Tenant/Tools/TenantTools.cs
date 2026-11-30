using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Tenant.Tools;

/// <summary>
/// MCP tools for brick 10 - Tenant (Bureau Network).
/// Tools call into the Tenant module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class TenantTools
{
    [McpServerTool(Name = "tenant_status", ReadOnly = true)]
    [Description("Returns the status of the Tenant module.")]
    public object Status() => new { module = "Tenant", status = "ok" };
}
