using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Notification.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Notification")]
public sealed class NotificationController(INotificationMessageService service) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        Results.Ok(await service.ListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IResult> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await service.FindAsync(id, cancellationToken) is { } response
                    ? Results.Ok(response)
                    : Results.NotFound();

    [HttpPost]
    public async Task<IResult> CreateAsync(CancellationToken cancellationToken)
    {
                var response = await service.CreateAsync(cancellationToken);
                return Results.Created($"/api/notifications/{response.Id}", response);
            }

    [HttpGet("statistics")]
    public async Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        Results.Ok(await service.CalculateStatisticsAsync(cancellationToken));
}
