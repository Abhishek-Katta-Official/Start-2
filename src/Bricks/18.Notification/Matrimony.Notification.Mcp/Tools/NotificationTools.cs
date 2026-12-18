using System.ComponentModel;
using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Notification.Mcp.Tools;

[McpServerToolType]
public sealed class NotificationTools(INotificationStatisticsService statistics)
{
    [McpServerTool(Name = "notification_calculate_statistics", ReadOnly = true)]
    [Description("Counts stored notifications: total, active, dismissed, pending, sent and failed.")]
    public Task<NotificationStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        statistics.CalculateStatisticsAsync(cancellationToken);
}
