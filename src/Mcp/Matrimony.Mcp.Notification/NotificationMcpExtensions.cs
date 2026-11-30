using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Notification.Tools;

namespace Matrimony.Mcp.Notification;

public static class NotificationMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Notification brick.</summary>
    public static IMcpServerBuilder AddNotificationTools(this IMcpServerBuilder builder) =>
        builder.WithTools<NotificationTools>();
}
