using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Interest.Api.Endpoints;

public static class InterestAdministrationEndpoints
{
    public static void MapAdministrationEndpoints(this RouteGroupBuilder group)
    {
        group.MapSettingsEndpoints();
        group.MapPolicyEndpoints();
        group.MapModerationEndpoints();
    }

    private static void MapSettingsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/settings", (IEngagementSettingsService service, CancellationToken cancellationToken) =>
            service.ReadAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPut("/settings", (EngagementSettingsRequest request, ClaimsPrincipal user, IEngagementSettingsService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.PlatformAdmin);
        group.MapGet("/statistics", (IInterestModerationService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
    }

    private static void MapPolicyEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/admin/policies", (string? scope, Guid? scopeId, IInterestPolicyService service, CancellationToken cancellationToken) =>
            service.ListAsync(scope, scopeId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.ConfigView));
        group.MapPost("/admin/policies", (InterestPolicyRequest request, ClaimsPrincipal user, IInterestPolicyService service, CancellationToken cancellationToken) =>
            service.CreateDraftAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.ConfigManage));
        group.MapPut("/admin/policies/{policyId:guid}", (Guid policyId, InterestPolicyRequest request, ClaimsPrincipal user, IInterestPolicyService service, CancellationToken cancellationToken) =>
            service.UpdateDraftAsync(user.ReadUserId(), policyId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.ConfigManage));
        group.MapPost("/admin/policies/{policyId:guid}/publish", (Guid policyId, ClaimsPrincipal user, IInterestPolicyService service, CancellationToken cancellationToken) =>
            service.PublishAsync(user.ReadUserId(), policyId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.ConfigPublish));
    }

    private static void MapModerationEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/admin/moderation", (ClaimsPrincipal user, IInterestModerationService service, CancellationToken cancellationToken) =>
            service.ListUnderReviewAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.ModerationView));
        group.MapPost("/admin/{interestId:guid}/hold", (Guid interestId, InterestReasonRequest request, ClaimsPrincipal user, IInterestModerationService service, CancellationToken cancellationToken) =>
            service.HoldAsync(user.ReadUserId(), interestId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.ModerationManage));
        group.MapPost("/admin/{interestId:guid}/review", (Guid interestId, InterestReviewRequest request, ClaimsPrincipal user, IInterestModerationService service, CancellationToken cancellationToken) =>
            service.ReviewAsync(user.ReadUserId(), interestId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.ModerationManage));
        group.MapPost("/admin/{interestId:guid}/cancel", (Guid interestId, InterestReasonRequest request, ClaimsPrincipal user, IInterestModerationService service, CancellationToken cancellationToken) =>
            service.CancelAsync(user.ReadUserId(), interestId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.Cancel));
        group.MapGet("/admin/audit", (Guid? interestId, int? take, IInterestModerationService service, CancellationToken cancellationToken) =>
            service.ListAuditAsync(interestId, take, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(InterestPermissions.AuditView));
    }
}
