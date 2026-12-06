using Matrimony.SharedKernel;
using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Notification.Api.Endpoints;

public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/notifications").WithTags("Notification").RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/", async (INotificationMessageService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, INotificationMessageService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        group.MapPost("/", async (INotificationMessageService service, CancellationToken cancellationToken) =>
        {
            var response = await service.CreateAsync(cancellationToken);
            return Results.Created($"/api/notifications/{response.Id}", response);
        });

        group.MapGet("/statistics", async (INotificationMessageService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
