using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Admin.Tools;

namespace Matrimony.Mcp.Admin;

public static class AdminMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Admin brick.</summary>
    public static IMcpServerBuilder AddAdminTools(this IMcpServerBuilder builder) =>
        builder.WithTools<AdminTools>();
}
