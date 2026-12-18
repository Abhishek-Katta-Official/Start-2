using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Chat.Api.Controllers;

[ApiController]
[Route("api/chat/conversations/{conversationId:guid}")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Chat")]
public sealed class ConversationActionController(IConversationService service) : ControllerBase
{
    [HttpPost("read")]
    public Task<IResult> MarkReadAsync(Guid conversationId, MarkReadRequest request, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.MarkReadAsync(User.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync();

    [HttpPost("delivered")]
    public Task<IResult> MarkDeliveredAsync(Guid conversationId, MarkDeliveredRequest request, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.MarkDeliveredAsync(User.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync();

    [HttpPut("preferences")]
    public Task<IResult> UpdatePreferencesAsync(Guid conversationId, ConversationPreferenceRequest request, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.UpdatePreferencesAsync(User.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync();

    [HttpPost("close")]
    public Task<IResult> CloseAsync(Guid conversationId, CloseConversationRequest request, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.CloseAsync(User.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync();

    [HttpPost("reports")]
    public Task<IResult> ReportAsync(Guid conversationId, ReportConversationRequest request, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.ReportAsync(User.ReadUserId(), memberUserId, conversationId, request, cancellationToken).ToOkAsync();
}
