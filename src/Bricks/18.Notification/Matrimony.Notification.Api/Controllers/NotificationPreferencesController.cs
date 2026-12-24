using Matrimony.Endpoints;
using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Notification.Api.Controllers;

[ApiController]
[Route("api/notifications/preferences")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Notification")]
public sealed class NotificationPreferencesController(INotificationPreferenceService preferences) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Reads the caller's notification preferences, with defaults for anything not chosen yet.")]
    public Task<NotificationPreferencesResponse> ReadAsync(CancellationToken cancellationToken) =>
        preferences.ReadMineAsync(User.ReadUserId(), cancellationToken);

    [HttpPut]
    [EndpointSummary("Saves the caller's notification preferences; expectedVersion must match the version last read.")]
    public Task<NotificationPreferencesResponse> UpdateAsync(UpdateNotificationPreferencesRequest request, CancellationToken cancellationToken) =>
        preferences.UpdateMineAsync(User.ReadUserId(), request, cancellationToken);
}
