using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Matching.Tools;

namespace Matrimony.Mcp.Matching;

public static class MatchingMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Matching brick.</summary>
    public static IMcpServerBuilder AddMatchingTools(this IMcpServerBuilder builder) =>
        builder.WithTools<MatchingTools>();
}
