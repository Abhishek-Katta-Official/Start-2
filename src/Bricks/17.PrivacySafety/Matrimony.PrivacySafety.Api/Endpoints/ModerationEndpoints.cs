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

public static class ModerationEndpoints
{
    public static RouteGroupBuilder MapModerationEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/admin/moderation/queue", (string? status, IModerationService service, CancellationToken cancellationToken) =>
            service.ListQueueAsync(status, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationView));
        group.MapGet("/admin/moderation/{caseId:guid}", (Guid caseId, ClaimsPrincipal user, IModerationService service, CancellationToken cancellationToken) =>
            service.OpenAsync(user.ReadUserId(), caseId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationView));
        group.MapPost("/admin/moderation/{caseId:guid}/assign", (Guid caseId, AssignModerationCaseRequest request, ClaimsPrincipal user, IModerationService service, CancellationToken cancellationToken) =>
            service.AssignAsync(user.ReadUserId(), caseId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationAssign));
        group.MapPost("/admin/moderation/{caseId:guid}/notes", (Guid caseId, AddModerationNoteRequest request, ClaimsPrincipal user, IModerationService service, CancellationToken cancellationToken) =>
            service.AddNoteAsync(user.ReadUserId(), caseId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationAction));
        group.MapPost("/admin/moderation/{caseId:guid}/actions", (Guid caseId, TakeModerationActionRequest request, ClaimsPrincipal user, IModerationService service, CancellationToken cancellationToken) =>
            service.TakeActionAsync(user.ReadUserId(), caseId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ModerationAction));
        return group;
    }
}
