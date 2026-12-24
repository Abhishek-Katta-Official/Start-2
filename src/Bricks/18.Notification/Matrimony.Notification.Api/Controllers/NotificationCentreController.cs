using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Matrimony.Notification.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Tags("Notification")]
public sealed class NotificationCentreController(INotificationCentreService centre) : ControllerBase
{
    [HttpGet("mine")]
    [EndpointSummary("Lists the caller's notifications, newest first, one page at a time.")]
    public Task<NotificationPageResponse> ListMineAsync([FromQuery] NotificationListRequest request, CancellationToken cancellationToken) =>
        centre.ListMineAsync(User.ReadUserId(), request, cancellationToken);

    [HttpGet("mine/unread-count")]
    [EndpointSummary("Counts the caller's unread notifications for the bell.")]
    public Task<NotificationUnreadCountResponse> CountUnreadAsync(CancellationToken cancellationToken) =>
        centre.CountUnreadAsync(User.ReadUserId(), cancellationToken);

    [HttpGet("{notificationId:guid}")]
    [EndpointSummary("Finds one of the caller's notifications.")]
    public Task<NotificationItemResponse> FindMineAsync(Guid notificationId, CancellationToken cancellationToken) =>
        centre.FindMineAsync(User.ReadUserId(), notificationId, cancellationToken);

    [HttpPost("{notificationId:guid}/read")]
    [EndpointSummary("Marks one of the caller's notifications read.")]
    public Task<NotificationUnreadCountResponse> MarkReadAsync(Guid notificationId, CancellationToken cancellationToken) =>
        centre.MarkReadAsync(User.ReadUserId(), notificationId, cancellationToken);

    [HttpPost("read-all")]
    [EndpointSummary("Marks the caller's notifications read up to a moment, optionally in one category.")]
    public Task<NotificationUnreadCountResponse> MarkAllReadAsync([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] MarkNotificationsReadRequest? request, CancellationToken cancellationToken) =>
        centre.MarkAllReadAsync(User.ReadUserId(), request ?? new MarkNotificationsReadRequest(), cancellationToken);

    [HttpPost("{notificationId:guid}/dismiss")]
    [EndpointSummary("Removes one of the caller's notifications from the list.")]
    public Task<NotificationUnreadCountResponse> DismissAsync(Guid notificationId, CancellationToken cancellationToken) =>
        centre.DismissAsync(User.ReadUserId(), notificationId, cancellationToken);
}
