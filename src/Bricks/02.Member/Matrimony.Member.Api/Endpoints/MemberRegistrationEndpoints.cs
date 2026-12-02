using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Member.Api.Endpoints;

public static class MemberRegistrationEndpoints
{
    public static void MapMemberRegistrationEndpoints(this RouteGroupBuilder group)
    {
        var signedIn = group.MapGroup("/").RequireAuthorization(AuthorizationPolicies.SignedIn);
        signedIn.MapPost("/", (RegisterMemberRequest request, ClaimsPrincipal user, IMemberRegistrationService service, CancellationToken cancellationToken) =>
            service.RegisterAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        signedIn.MapPost("/registrations", (RegisterMemberRequest request, ClaimsPrincipal user, IMemberRegistrationService service, CancellationToken cancellationToken) =>
            service.RegisterAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        signedIn.MapPost("/duplicates/check", (DuplicateCheckRequest request, ClaimsPrincipal user, IMemberRegistrationService service, CancellationToken cancellationToken) =>
            service.CheckDuplicatesAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        signedIn.MapRegistrationLookupEndpoints();
    }

    private static void MapRegistrationLookupEndpoints(this RouteGroupBuilder signedIn)
    {
        signedIn.MapGet("/registrations/{registrationId:guid}", (Guid registrationId, ClaimsPrincipal user, IMemberRegistrationService service, CancellationToken cancellationToken) =>
            service.FindRegistrationAsync(user.ReadUserId(), registrationId, cancellationToken).ToOkAsync());
        signedIn.MapGet("/{memberId:guid}/registration", (Guid memberId, ClaimsPrincipal user, IMemberRegistrationService service, CancellationToken cancellationToken) =>
            service.FindMemberRegistrationAsync(user.ReadUserId(), memberId, cancellationToken).ToOkOrNotFoundAsync());
        signedIn.MapPost("/invitations/accept", (AcceptInvitationRequest request, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.AcceptInvitationAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
    }
}
