using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class MyAccountEndpoints
{
    public static void MapMyAccountEndpoints(this RouteGroupBuilder group)
    {
        var me = group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn);
        me.MapGet("/", (ClaimsPrincipal user, IUserAccountService service, CancellationToken cancellationToken) => service.FindCurrentAsync(user.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync());
        me.MapPatch("/", (UpdateMyAccountRequest request, ClaimsPrincipal user, IAccountService service, CancellationToken cancellationToken) => service.UpdateAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        me.MapGet("/permissions", (ClaimsPrincipal user, IAccountService service, CancellationToken cancellationToken) => service.ReadPermissionsAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        me.MapContactEndpoints();
        me.MapSessionEndpoints();
    }

    private static void MapContactEndpoints(this RouteGroupBuilder me)
    {
        me.MapGet("/contacts", (ClaimsPrincipal user, IAccountService service, CancellationToken cancellationToken) => service.ListContactsAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        me.MapPost("/contacts", (AddContactRequest request, ClaimsPrincipal user, IAccountService service, CancellationToken cancellationToken) => service.AddContactAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        me.MapPost("/contacts/verify", (VerifyChallengeRequest request, ClaimsPrincipal user, IAccountService service, CancellationToken cancellationToken) => service.VerifyContactAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        me.MapPut("/contacts/{contactId:guid}/primary", (Guid contactId, ClaimsPrincipal user, IAccountService service, CancellationToken cancellationToken) => service.MakePrimaryAsync(user.ReadUserId(), contactId, cancellationToken).ToOkAsync());
        me.MapDelete("/contacts/{contactId:guid}", (Guid contactId, ClaimsPrincipal user, IAccountService service, CancellationToken cancellationToken) => service.RemoveContactAsync(user.ReadUserId(), contactId, cancellationToken).ToOkAsync());
    }

    private static void MapSessionEndpoints(this RouteGroupBuilder me)
    {
        me.MapGet("/sessions", (ClaimsPrincipal user, ISessionService service, CancellationToken cancellationToken) => service.ListAsync(user.ReadUserId(), user.ReadSessionId(), cancellationToken).ToOkAsync());
        me.MapDelete("/sessions/{sessionId:guid}", (Guid sessionId, ClaimsPrincipal user, ISessionService service, CancellationToken cancellationToken) => service.RevokeAsync(user.ReadUserId(), sessionId, user.ReadSessionId(), cancellationToken).ToOkAsync());
    }
}
