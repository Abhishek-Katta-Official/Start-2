using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Notification.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Notification")]
public sealed class NotificationController(INotificationStatisticsService statistics) : ControllerBase
{
    [HttpGet("statistics")]
    [EndpointSummary("Counts notifications by delivery state for staff reporting.")]
    public Task<NotificationStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        statistics.CalculateStatisticsAsync(cancellationToken);
}
