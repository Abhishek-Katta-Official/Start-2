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

public static class PrivacyOversightEndpoints
{
    public static RouteGroupBuilder MapPrivacyOversightEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/admin/audit", (Guid? subjectUserId, int? take, IPrivacyOversightService service, CancellationToken cancellationToken) =>
            service.ListAuditAsync(subjectUserId, take, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.AuditView));
        group.MapGet("/admin/decisions", (Guid actorUserId, Guid subjectUserId, string action, IPrivacyOversightService service, CancellationToken cancellationToken) =>
            service.DecideAsync(actorUserId, subjectUserId, action, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.AuditView));
        group.MapGet("/statistics", (IPrivacyOversightService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        return group;
    }
}
