using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Member.Tools;

namespace Matrimony.Mcp.Member;

public static class MemberMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Member brick.</summary>
    public static IMcpServerBuilder AddMemberTools(this IMcpServerBuilder builder) =>
        builder.WithTools<MemberTools>();
}
