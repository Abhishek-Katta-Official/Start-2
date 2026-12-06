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

public static class RestrictionEndpoints
{
    public static RouteGroupBuilder MapRestrictionEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/admin/restrictions", (Guid subjectUserId, IRestrictionService service, CancellationToken cancellationToken) =>
            service.ListForSubjectAsync(subjectUserId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationView));
        group.MapGet("/admin/restrictions/pending", (IRestrictionService service, CancellationToken cancellationToken) =>
            service.ListPendingApprovalAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationAction));
        group.MapPost("/admin/restrictions/{restrictionId:guid}/review", (Guid restrictionId, ReviewRestrictionRequest request, ClaimsPrincipal user, IRestrictionService service, CancellationToken cancellationToken) =>
            service.ReviewAsync(user.ReadUserId(), restrictionId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationAction));
        group.MapPost("/admin/restrictions/{restrictionId:guid}/lift", (Guid restrictionId, ClaimsPrincipal user, IRestrictionService service, CancellationToken cancellationToken) =>
            service.LiftAsync(user.ReadUserId(), restrictionId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationAction));
        group.MapPost("/admin/restrictions/{restrictionId:guid}/appeal-decision", (Guid restrictionId, DecideAppealRequest request, ClaimsPrincipal user, IRestrictionService service, CancellationToken cancellationToken) =>
            service.DecideAppealAsync(user.ReadUserId(), restrictionId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationAppealReview));
        return group;
    }
}
