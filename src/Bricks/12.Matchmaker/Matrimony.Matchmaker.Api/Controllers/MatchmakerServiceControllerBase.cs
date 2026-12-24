using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Values;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matchmaker.Api.Controllers;

public abstract class MatchmakerServiceControllerBase(IMemberMatchmakerService service) : ControllerBase
{
    protected abstract MatchmakerServiceActor Actor { get; }

    [HttpGet]
    [EndpointSummary("Shows who looks after the member, what they may do, proposed matches and what was done.")]
    public Task<MatchmakerServiceResponse> OpenAsync(CancellationToken cancellationToken) =>
        service.OpenAsync(Actor, cancellationToken);

    [HttpPut("permission")]
    [EndpointSummary("Decides what the matchmaker may do in the member's name, and for how long.")]
    public Task<MatchmakerServiceResponse> GrantPermissionAsync(GrantPermissionRequest request, CancellationToken cancellationToken) =>
        service.GrantPermissionAsync(Actor, request, cancellationToken);

    [HttpDelete("permission")]
    [EndpointSummary("Withdraws the permission at once.")]
    public Task<MatchmakerServiceResponse> WithdrawPermissionAsync(CancellationToken cancellationToken) =>
        service.WithdrawPermissionAsync(Actor, cancellationToken);

    [HttpPost("change-request")]
    [EndpointSummary("Asks the bureau for another matchmaker.")]
    public Task<MatchmakerServiceResponse> AskForChangeAsync(AskForChangeRequest request, CancellationToken cancellationToken) =>
        service.AskForChangeAsync(Actor, request, cancellationToken);

    [HttpPost("proposals/{proposalId:guid}/answer")]
    [EndpointSummary("Answers a proposed match. The other person is not told.")]
    public Task<MatchmakerServiceResponse> AnswerProposalAsync(Guid proposalId, AnswerProposalRequest request, CancellationToken cancellationToken) =>
        service.AnswerProposalAsync(Actor, proposalId, request, cancellationToken);
}
