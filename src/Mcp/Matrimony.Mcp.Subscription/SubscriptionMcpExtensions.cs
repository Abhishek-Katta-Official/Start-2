using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Subscription.Tools;

namespace Matrimony.Mcp.Subscription;

public static class SubscriptionMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Subscription brick.</summary>
    public static IMcpServerBuilder AddSubscriptionTools(this IMcpServerBuilder builder) =>
        builder.WithTools<SubscriptionTools>();
}
