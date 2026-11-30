using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Search.Tools;

namespace Matrimony.Mcp.Search;

public static class SearchMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Search brick.</summary>
    public static IMcpServerBuilder AddSearchTools(this IMcpServerBuilder builder) =>
        builder.WithTools<SearchTools>();
}
