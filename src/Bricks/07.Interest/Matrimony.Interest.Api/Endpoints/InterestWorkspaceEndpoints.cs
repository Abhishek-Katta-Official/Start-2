using Matrimony.Endpoints;
using Matrimony.Interest.Api.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Interest.Api.Endpoints;

public static class InterestWorkspaceEndpoints
{
    public static void MapWorkspaceEndpoints(this RouteGroupBuilder group, InterestTarget target)
    {
        group.MapReadEndpoints(target);
        group.MapActionEndpoints(target);
        group.MapConnectionEndpoints(target);
    }

    private static void MapReadEndpoints(this RouteGroupBuilder group, InterestTarget target)
    {
        group.MapGet("/", (HttpContext http, IInterestService service, CancellationToken cancellationToken) =>
            service.ListInboxAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapGet("/sent", (HttpContext http, string? status, int? page, int? pageSize, IInterestService service, CancellationToken cancellationToken) =>
            service.ListAsync(target.Read(http), nameof(InterestDirection.Sent), status, page, pageSize, cancellationToken).ToOkAsync());
        group.MapGet("/received", (HttpContext http, string? status, int? page, int? pageSize, IInterestService service, CancellationToken cancellationToken) =>
            service.ListAsync(target.Read(http), nameof(InterestDirection.Received), status, page, pageSize, cancellationToken).ToOkAsync());
        group.MapGet("/pending", (HttpContext http, int? page, int? pageSize, IInterestService service, CancellationToken cancellationToken) =>
            service.ListAsync(target.Read(http), null, "pending", page, pageSize, cancellationToken).ToOkAsync());
        group.MapGet("/summary", (HttpContext http, IInterestService service, CancellationToken cancellationToken) =>
            service.SummarizeAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapDetailEndpoints(target);
    }

    private static void MapDetailEndpoints(this RouteGroupBuilder group, InterestTarget target)
    {
        group.MapGet("/counts", (HttpContext http, IInterestService service, CancellationToken cancellationToken) =>
            service.SummarizeAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapGet("/policies/effective", (HttpContext http, IInterestPolicyService service, CancellationToken cancellationToken) =>
            service.ReadEffectiveAsync(target.Read(http).MemberUserId, cancellationToken).ToOkAsync());
        group.MapGet("/{interestId:guid}", (HttpContext http, Guid interestId, IInterestService service, CancellationToken cancellationToken) =>
            service.FindAsync(target.Read(http), interestId, cancellationToken).ToOkAsync());
        group.MapGet("/{interestId:guid}/history", (HttpContext http, Guid interestId, IInterestService service, CancellationToken cancellationToken) =>
            service.ListHistoryAsync(target.Read(http), interestId, cancellationToken).ToOkAsync());
    }

    private static void MapActionEndpoints(this RouteGroupBuilder group, InterestTarget target)
    {
        group.MapPost("/", (HttpContext http, SendInterestRequest request, IInterestActionService service, CancellationToken cancellationToken) =>
            service.SendAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapPost("/{interestId:guid}/accept", (HttpContext http, Guid interestId, InterestActionRequest? request, IInterestActionService service, CancellationToken cancellationToken) =>
            service.AcceptAsync(target.Read(http), interestId, request, cancellationToken).ToOkAsync());
        group.MapPost("/{interestId:guid}/decline", (HttpContext http, Guid interestId, InterestActionRequest? request, IInterestActionService service, CancellationToken cancellationToken) =>
            service.DeclineAsync(target.Read(http), interestId, request, cancellationToken).ToOkAsync());
        group.MapPost("/{interestId:guid}/withdraw", (HttpContext http, Guid interestId, InterestActionRequest? request, IInterestActionService service, CancellationToken cancellationToken) =>
            service.WithdrawAsync(target.Read(http), interestId, request, cancellationToken).ToOkAsync());
        group.MapInformationEndpoints(target);
    }

    private static void MapInformationEndpoints(this RouteGroupBuilder group, InterestTarget target)
    {
        group.MapPost("/{interestId:guid}/request-information", (HttpContext http, Guid interestId, InterestActionRequest request, IInterestActionService service, CancellationToken cancellationToken) =>
            service.RequestInformationAsync(target.Read(http), interestId, request, cancellationToken).ToOkAsync());
        group.MapPost("/{interestId:guid}/respond-information", (HttpContext http, Guid interestId, InterestActionRequest request, IInterestActionService service, CancellationToken cancellationToken) =>
            service.RespondInformationAsync(target.Read(http), interestId, request, cancellationToken).ToOkAsync());
        group.MapPost("/{interestId:guid}/remind", (HttpContext http, Guid interestId, IInterestActionService service, CancellationToken cancellationToken) =>
            service.RemindAsync(target.Read(http), interestId, cancellationToken).ToOkAsync());
    }

    private static void MapConnectionEndpoints(this RouteGroupBuilder group, InterestTarget target)
    {
        group.MapGet("/connections", (HttpContext http, IInterestConnectionService service, CancellationToken cancellationToken) =>
            service.ListAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapGet("/connections/{connectionId:guid}", (HttpContext http, Guid connectionId, IInterestConnectionService service, CancellationToken cancellationToken) =>
            service.FindAsync(target.Read(http), connectionId, cancellationToken).ToOkAsync());
        group.MapPost("/connections/{connectionId:guid}/close", (HttpContext http, Guid connectionId, InterestReasonRequest request, IInterestConnectionService service, CancellationToken cancellationToken) =>
            service.CloseAsync(target.Read(http), connectionId, request, cancellationToken).ToOkAsync());
    }
}
