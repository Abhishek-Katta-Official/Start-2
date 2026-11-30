using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Tenant.Tools;

namespace Matrimony.Mcp.Tenant;

public static class TenantMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Tenant brick.</summary>
    public static IMcpServerBuilder AddTenantTools(this IMcpServerBuilder builder) =>
        builder.WithTools<TenantTools>();
}
