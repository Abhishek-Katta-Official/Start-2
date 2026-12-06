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

public static class ConsentEndpoints
{
    public static RouteGroupBuilder MapConsentEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/consents/purposes", (IConsentService service, CancellationToken cancellationToken) => service.ListPurposesAsync(cancellationToken).ToOkAsync());
        group.MapGet("/consents", (ClaimsPrincipal user, IConsentService service, CancellationToken cancellationToken) => service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapPost("/consents", (CaptureConsentRequest request, ClaimsPrincipal user, IConsentService service, CancellationToken cancellationToken) =>
            service.CaptureAsync(user.ReadUserId(), user.ReadUserId(), request, cancellationToken).ToOkAsync());
        group.MapPost("/consents/{recordId:guid}/withdraw", (Guid recordId, ClaimsPrincipal user, IConsentService service, CancellationToken cancellationToken) =>
            service.WithdrawAsync(user.ReadUserId(), recordId, cancellationToken).ToOkAsync());
        return group.MapStaffConsentEndpoints();
    }

    private static RouteGroupBuilder MapStaffConsentEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/members/{memberUserId:guid}/consents", (Guid memberUserId, IConsentService service, CancellationToken cancellationToken) =>
            service.ListAsync(memberUserId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ConsentView));
        group.MapPost("/members/{memberUserId:guid}/consents", (Guid memberUserId, CaptureConsentRequest request, ClaimsPrincipal user, IConsentService service, CancellationToken cancellationToken) =>
            service.CaptureAsync(user.ReadUserId(), memberUserId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.ConsentGrant));
        group.MapPost("/admin/consents/purposes/{purposeCode}/texts", (string purposeCode, PublishConsentTextRequest request, ClaimsPrincipal user, IConsentService service, CancellationToken cancellationToken) =>
            service.PublishTextAsync(user.ReadUserId(), purposeCode, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.PolicyManage));
        return group;
    }
}
