using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Interest.Tools;

namespace Matrimony.Mcp.Interest;

public static class InterestMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Interest brick.</summary>
    public static IMcpServerBuilder AddInterestTools(this IMcpServerBuilder builder) =>
        builder.WithTools<InterestTools>();
}
