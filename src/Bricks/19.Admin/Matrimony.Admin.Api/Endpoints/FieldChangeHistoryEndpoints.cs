using System.Security.Claims;
using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Admin.Api.Endpoints;

public static class FieldChangeHistoryEndpoints
{
    public static IEndpointRouteBuilder MapFieldChangeHistoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/admin/history").WithTags("Admin");
        group.MapGet("/", ([AsParameters] FieldChangeHistoryRequest request, IFieldChangeHistoryService service, CancellationToken cancellationToken) =>
            service.ListAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapPost("/{id:guid}/revert", (Guid id, ClaimsPrincipal user, IFieldChangeHistoryService service, CancellationToken cancellationToken) =>
            service.RevertAsync(id, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.HISTORY.REVERT"));
        return endpoints;
    }
}
