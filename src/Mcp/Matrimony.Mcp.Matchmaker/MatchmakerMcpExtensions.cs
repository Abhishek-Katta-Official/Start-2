using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Matchmaker.Tools;

namespace Matrimony.Mcp.Matchmaker;

public static class MatchmakerMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Matchmaker brick.</summary>
    public static IMcpServerBuilder AddMatchmakerTools(this IMcpServerBuilder builder) =>
        builder.WithTools<MatchmakerTools>();
}
