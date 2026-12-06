using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Chat.Api.Endpoints;

public static class ChatEndpoints
{
    public static IEndpointRouteBuilder MapChatEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/chat").WithTags("Chat").RequireAuthorization(AuthorizationPolicies.SignedIn)
            .MapConversationEndpoints()
            .MapConversationActionEndpoints()
            .MapChatMessageEndpoints();
        return endpoints;
    }
}
