using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Crm.Tools;

namespace Matrimony.Mcp.Crm;

public static class CrmMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Crm brick.</summary>
    public static IMcpServerBuilder AddCrmTools(this IMcpServerBuilder builder) =>
        builder.WithTools<CrmTools>();
}
