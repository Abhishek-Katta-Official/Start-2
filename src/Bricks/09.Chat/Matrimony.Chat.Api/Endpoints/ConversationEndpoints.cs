using System.Security.Claims;
using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Chat.Api.Endpoints;

public static class ConversationEndpoints
{
    public static RouteGroupBuilder MapConversationEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/conversations", (OpenConversationRequest request, Guid? memberUserId, ClaimsPrincipal user, IConversationService service, CancellationToken cancellationToken) =>
            service.OpenAsync(user.ReadUserId(), memberUserId, request, cancellationToken).ToOkAsync());
        group.MapGet("/conversations", (Guid? memberUserId, ClaimsPrincipal user, IConversationService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), memberUserId, cancellationToken).ToOkAsync());
        group.MapGet("/conversations/{conversationId:guid}", (Guid conversationId, Guid? memberUserId, ClaimsPrincipal user, IConversationService service, CancellationToken cancellationToken) =>
            service.FindAsync(user.ReadUserId(), memberUserId, conversationId, cancellationToken).ToOkAsync());
        group.MapGet("/statistics", (IConversationService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        return group;
    }
}
