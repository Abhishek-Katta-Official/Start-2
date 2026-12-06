using System.Security.Claims;
using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Chat.Api.Endpoints;

public static class ChatMessageEndpoints
{
    public static RouteGroupBuilder MapChatMessageEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/conversations/{conversationId:guid}/messages", (Guid conversationId, long? before, long? after, int? limit, Guid? memberUserId, ClaimsPrincipal user, IChatMessageService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), memberUserId, conversationId, before, after, limit, cancellationToken).ToOkAsync());
        group.MapPost("/conversations/{conversationId:guid}/messages", (Guid conversationId, SendMessageRequest request, Guid? memberUserId, ClaimsPrincipal user, IChatMessageService service, CancellationToken cancellationToken) =>
            service.SendAsync(user.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync());
        group.MapPut("/messages/{messageId:guid}", (Guid messageId, EditMessageRequest request, Guid? memberUserId, ClaimsPrincipal user, IChatMessageService service, CancellationToken cancellationToken) =>
            service.EditAsync(user.ReadUserId(), memberUserId, messageId, request, cancellationToken).ToOkAsync());
        group.MapDelete("/messages/{messageId:guid}", (Guid messageId, Guid? memberUserId, ClaimsPrincipal user, IChatMessageService service, CancellationToken cancellationToken) =>
            service.DeleteAsync(user.ReadUserId(), memberUserId, messageId, cancellationToken).ToOkAsync());
        return group;
    }
}
