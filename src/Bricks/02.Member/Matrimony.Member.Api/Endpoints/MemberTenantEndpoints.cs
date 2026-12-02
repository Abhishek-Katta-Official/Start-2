using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Member.Api.Endpoints;

public static class MemberTenantEndpoints
{
    public static void MapMemberTenantEndpoints(this RouteGroupBuilder group)
    {
        var member = group.MapGroup("/{memberId:guid}").RequireAuthorization(AuthorizationPolicies.SignedIn);
        member.MapGet("/tenants", (Guid memberId, ClaimsPrincipal user, IMemberTenantService service, CancellationToken cancellationToken) =>
            service.ListTenantsAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        member.MapPost("/tenants", (Guid memberId, AssociateTenantRequest request, ClaimsPrincipal user, IMemberTenantService service, CancellationToken cancellationToken) =>
            service.AssociateAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        member.MapPost("/tenants/{tenantMembershipId:guid}/transfer", (Guid memberId, Guid tenantMembershipId, TransferTenantRequest request, ClaimsPrincipal user, IMemberTenantService service, CancellationToken cancellationToken) =>
            service.TransferTenantAsync(user.ReadUserId(), memberId, tenantMembershipId, request, cancellationToken).ToOkAsync());
        member.MapBranchEndpoints();
    }

    private static void MapBranchEndpoints(this RouteGroupBuilder member)
    {
        member.MapGet("/branches/history", (Guid memberId, ClaimsPrincipal user, IMemberTenantService service, CancellationToken cancellationToken) =>
            service.ListBranchHistoryAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        member.MapPost("/branches", (Guid memberId, AssignBranchRequest request, ClaimsPrincipal user, IMemberTenantService service, CancellationToken cancellationToken) =>
            service.AssignBranchAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        member.MapPost("/branches/transfer", (Guid memberId, TransferBranchRequest request, ClaimsPrincipal user, IMemberTenantService service, CancellationToken cancellationToken) =>
            service.TransferBranchAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
    }
}
