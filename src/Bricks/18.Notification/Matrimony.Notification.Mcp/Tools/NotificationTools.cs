using System.ComponentModel;
using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Notification.Mcp.Tools;

[McpServerToolType]
public sealed class NotificationTools(INotificationStatisticsService statistics, INotificationCentreService centre)
{
    [McpServerTool(Name = "notification_calculate_statistics", ReadOnly = true)]
    [Description("Counts stored notifications: total, active, dismissed, pending, sent and failed.")]
    public Task<NotificationStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        statistics.CalculateStatisticsAsync(cancellationToken);

    [McpServerTool(Name = "notification_list_mine", ReadOnly = true)]
    [Description("Lists one user's in-app notifications, newest first, with the unread count and a cursor for the next page.")]
    public Task<NotificationPageResponse> ListMineAsync(
        [Description("The user id whose notifications to list.")] Guid userId,
        [Description("Optional category: Security, Transactional, Service or Marketing.")] string? category,
        [Description("Optional cursor from the previous page.")] string? before,
        [Description("Page size, 1 to 50; 20 when omitted.")] int? limit,
        CancellationToken cancellationToken) =>
        centre.ListMineAsync(userId, new NotificationListRequest(category, before, limit), cancellationToken);
}
