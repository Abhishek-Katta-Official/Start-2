using System.Security.Claims;
using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Chat.Api.Endpoints;

public static class ConversationActionEndpoints
{
    public static RouteGroupBuilder MapConversationActionEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/conversations/{conversationId:guid}/read", (Guid conversationId, MarkReadRequest request, Guid? memberUserId, ClaimsPrincipal user, IConversationService service, CancellationToken cancellationToken) =>
            service.MarkReadAsync(user.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync());
        group.MapPut("/conversations/{conversationId:guid}/preferences", (Guid conversationId, ConversationPreferenceRequest request, Guid? memberUserId, ClaimsPrincipal user, IConversationService service, CancellationToken cancellationToken) =>
            service.UpdatePreferencesAsync(user.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync());
        group.MapPost("/conversations/{conversationId:guid}/close", (Guid conversationId, CloseConversationRequest request, Guid? memberUserId, ClaimsPrincipal user, IConversationService service, CancellationToken cancellationToken) =>
            service.CloseAsync(user.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync());
        group.MapPost("/conversations/{conversationId:guid}/reports", (Guid conversationId, ReportConversationRequest request, Guid? memberUserId, ClaimsPrincipal user, IConversationService service, CancellationToken cancellationToken) =>
            service.ReportAsync(user.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync());
        return group;
    }
}
