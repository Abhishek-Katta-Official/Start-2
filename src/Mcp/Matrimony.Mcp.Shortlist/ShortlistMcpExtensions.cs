using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Shortlist.Tools;

namespace Matrimony.Mcp.Shortlist;

public static class ShortlistMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Shortlist brick.</summary>
    public static IMcpServerBuilder AddShortlistTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ShortlistTools>();
}
