using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.PrivacySafety.Api.Endpoints;

public static class DataSubjectRequestEndpoints
{
    public static RouteGroupBuilder MapDataSubjectRequestEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/data-subject-requests", (CreateDataSubjectRequest request, ClaimsPrincipal user, IDataSubjectRequestService service, CancellationToken cancellationToken) =>
            service.CreateAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        group.MapGet("/data-subject-requests", (ClaimsPrincipal user, IDataSubjectRequestService service, CancellationToken cancellationToken) => service.ListMineAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapPost("/data-subject-requests/{requestId:guid}/cancel", (Guid requestId, ClaimsPrincipal user, IDataSubjectRequestService service, CancellationToken cancellationToken) =>
            service.CancelAsync(user.ReadUserId(), requestId, cancellationToken).ToOkAsync());
        group.MapGet("/admin/data-subject-requests", (IDataSubjectRequestService service, CancellationToken cancellationToken) =>
            service.ListOpenAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.DataRequestProcess));
        group.MapPost("/admin/data-subject-requests/{requestId:guid}/status", (Guid requestId, MoveDataSubjectRequest request, ClaimsPrincipal user, IDataSubjectRequestService service, CancellationToken cancellationToken) =>
            service.MoveAsync(user.ReadUserId(), requestId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.DataRequestProcess));
        return group;
    }
}
