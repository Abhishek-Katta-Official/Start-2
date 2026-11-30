using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.PrivacySafety.Tools;

namespace Matrimony.Mcp.PrivacySafety;

public static class PrivacySafetyMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the PrivacySafety brick.</summary>
    public static IMcpServerBuilder AddPrivacySafetyTools(this IMcpServerBuilder builder) =>
        builder.WithTools<PrivacySafetyTools>();
}
