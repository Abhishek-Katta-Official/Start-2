using System.ComponentModel;
using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Notification.Mcp.Tools;

[McpServerToolType]
public sealed class NotificationTools(INotificationMessageService service)
{
    [McpServerTool(Name = "notification_list", ReadOnly = true)]
    [Description("Lists every notification message record in the Notification brick.")]
    public Task<IReadOnlyList<NotificationMessageResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "notification_find", ReadOnly = true)]
    [Description("Finds one notification message record by its id.")]
    public Task<NotificationMessageResponse?> FindAsync(
        [Description("The notification message id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "notification_create", Destructive = false)]
    [Description("Creates a new notification message record in the Pending status.")]
    public Task<NotificationMessageResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "notification_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived notification message counts.")]
    public Task<NotificationMessageStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
