using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Identity.Tools;

namespace Matrimony.Mcp.Identity;

public static class IdentityMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Identity brick.</summary>
    public static IMcpServerBuilder AddIdentityTools(this IMcpServerBuilder builder) =>
        builder.WithTools<IdentityTools>();
}
