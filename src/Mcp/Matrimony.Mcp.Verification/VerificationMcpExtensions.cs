using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Verification.Tools;

namespace Matrimony.Mcp.Verification;

public static class VerificationMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Verification brick.</summary>
    public static IMcpServerBuilder AddVerificationTools(this IMcpServerBuilder builder) =>
        builder.WithTools<VerificationTools>();
}
