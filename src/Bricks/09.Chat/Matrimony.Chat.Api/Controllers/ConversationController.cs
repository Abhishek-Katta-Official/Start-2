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
public sealed class ConversationController(IConversationService service) : ControllerBase
{
    [HttpPost("conversations")]
    public Task<IResult> OpenAsync(OpenConversationRequest request, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.OpenAsync(User.ReadUserId(), memberUserId, request, cancellationToken).ToOkAsync();

    [HttpGet("conversations")]
    public Task<IResult> ListAsync(Guid? memberUserId, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), memberUserId, cancellationToken).ToOkAsync();

    [HttpGet("conversations/{conversationId:guid}")]
    public Task<IResult> FindAsync(Guid conversationId, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.FindAsync(User.ReadUserId(), memberUserId, conversationId, cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken).ToOkAsync();
}
