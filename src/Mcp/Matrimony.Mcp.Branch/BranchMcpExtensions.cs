using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Branch.Tools;

namespace Matrimony.Mcp.Branch;

public static class BranchMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Branch brick.</summary>
    public static IMcpServerBuilder AddBranchTools(this IMcpServerBuilder builder) =>
        builder.WithTools<BranchTools>();
}
