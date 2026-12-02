using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileReviewEndpoints
{
    public static void MapReviewEndpoints(this RouteGroupBuilder group)
    {
        var review = AuthorizationPolicies.Permission(ProfilePermissions.Review);
        group.MapGet("/review-queue", (IProfileLifecycleService service, CancellationToken cancellationToken) =>
            service.ListReviewQueueAsync(cancellationToken).ToOkAsync()).RequireAuthorization(review);
        group.MapPost("/{id:guid}/approve", (Guid id, ClaimsPrincipal user, IProfileLifecycleService service, CancellationToken cancellationToken) =>
            service.ApproveAsync(id, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(review);
        group.MapPost("/{id:guid}/reject", (Guid id, RejectProfileRequest request, ClaimsPrincipal user, IProfileLifecycleService service, CancellationToken cancellationToken) =>
            service.RejectAsync(id, user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(review);
    }
}
