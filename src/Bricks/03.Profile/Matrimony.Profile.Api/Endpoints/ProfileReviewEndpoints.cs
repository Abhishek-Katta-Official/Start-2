using System.Security.Claims;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileReviewEndpoints
{
    public static void MapReviewEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/review-queue", (IMemberProfileService service, CancellationToken cancellationToken) =>
            service.ListReviewQueueAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapPost("/{id:guid}/approve", (Guid id, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            service.ApproveAsync(id, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapPost("/{id:guid}/reject", (Guid id, RejectProfileRequest request, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            service.RejectAsync(id, user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapStaffProfileEndpoints();
    }
}
