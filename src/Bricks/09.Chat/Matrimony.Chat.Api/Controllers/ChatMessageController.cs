using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Chat.Api.Controllers;

[ApiController]
[Route("api/chat")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Chat")]
public sealed class ChatMessageController(IChatMessageService service) : ControllerBase
{
    [HttpGet("conversations/{conversationId:guid}/messages")]
    public Task<IResult> ListAsync(Guid conversationId, long? before, long? after, int? limit, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), memberUserId, conversationId, before, after, limit, cancellationToken).ToOkAsync();

    [HttpPost("conversations/{conversationId:guid}/messages")]
    public Task<IResult> SendAsync(Guid conversationId, SendMessageRequest request, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.SendAsync(User.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync();

    [HttpPut("messages/{messageId:guid}")]
    public Task<IResult> EditAsync(Guid messageId, EditMessageRequest request, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.EditAsync(User.ReadUserId(), memberUserId, messageId, request, cancellationToken).ToOkAsync();

    [HttpDelete("messages/{messageId:guid}")]
    public Task<IResult> DeleteAsync(Guid messageId, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.DeleteAsync(User.ReadUserId(), memberUserId, messageId, cancellationToken).ToOkAsync();
}
