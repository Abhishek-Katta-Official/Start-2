using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Profile.Tools;

namespace Matrimony.Mcp.Profile;

public static class ProfileMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Profile brick.</summary>
    public static IMcpServerBuilder AddProfileTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ProfileTools>();
}
