using Matrimony.Endpoints;
using Matrimony.Interest.Api.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Interest.Api.Controllers;

public abstract class InterestWorkspaceControllerBase(IInterestService nterestService, IInterestPolicyService nterestPolicyService, IInterestActionService nterestActionService, IInterestConnectionService nterestConnectionService) : ControllerBase
{
    protected abstract InterestTarget Target { get; }

    [HttpGet]
    public Task<IResult> ListInboxAsync(CancellationToken cancellationToken) =>
        nterestService.ListInboxAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("sent")]
    public Task<IResult> ListAsync(string? status, int? page, int? pageSize, CancellationToken cancellationToken) =>
        nterestService.ListAsync(Target.Read(HttpContext), nameof(InterestDirection.Sent), status, page, pageSize, cancellationToken).ToOkAsync();

    [HttpGet("received")]
    public Task<IResult> ListReceivedAsync(string? status, int? page, int? pageSize, CancellationToken cancellationToken) =>
        nterestService.ListAsync(Target.Read(HttpContext), nameof(InterestDirection.Received), status, page, pageSize, cancellationToken).ToOkAsync();

    [HttpGet("pending")]
    public Task<IResult> ListPendingAsync(int? page, int? pageSize, CancellationToken cancellationToken) =>
        nterestService.ListAsync(Target.Read(HttpContext), null, "pending", page, pageSize, cancellationToken).ToOkAsync();

    [HttpGet("summary")]
    public Task<IResult> SummarizeAsync(CancellationToken cancellationToken) =>
        nterestService.SummarizeAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("counts")]
    public Task<IResult> SummarizeCountsAsync(CancellationToken cancellationToken) =>
        nterestService.SummarizeAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("policies/effective")]
    public Task<IResult> ReadEffectiveAsync(CancellationToken cancellationToken) =>
        nterestPolicyService.ReadEffectiveAsync(Target.Read(HttpContext).MemberUserId, cancellationToken).ToOkAsync();

    [HttpGet("{interestId:guid}")]
    public Task<IResult> FindAsync(Guid interestId, CancellationToken cancellationToken) =>
        nterestService.FindAsync(Target.Read(HttpContext), interestId, cancellationToken).ToOkAsync();

    [HttpGet("{interestId:guid}/history")]
    public Task<IResult> ListHistoryAsync(Guid interestId, CancellationToken cancellationToken) =>
        nterestService.ListHistoryAsync(Target.Read(HttpContext), interestId, cancellationToken).ToOkAsync();

    [HttpPost]
    public Task<IResult> SendAsync(SendInterestRequest request, CancellationToken cancellationToken) =>
        nterestActionService.SendAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPost("{interestId:guid}/accept")]
    public Task<IResult> AcceptAsync(Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken) =>
        nterestActionService.AcceptAsync(Target.Read(HttpContext), interestId, request, cancellationToken).ToOkAsync();

    [HttpPost("{interestId:guid}/decline")]
    public Task<IResult> DeclineAsync(Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken) =>
        nterestActionService.DeclineAsync(Target.Read(HttpContext), interestId, request, cancellationToken).ToOkAsync();

    [HttpPost("{interestId:guid}/withdraw")]
    public Task<IResult> WithdrawAsync(Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken) =>
        nterestActionService.WithdrawAsync(Target.Read(HttpContext), interestId, request, cancellationToken).ToOkAsync();

    [HttpPost("{interestId:guid}/request-information")]
    public Task<IResult> RequestInformationAsync(Guid interestId, InterestActionRequest request, CancellationToken cancellationToken) =>
        nterestActionService.RequestInformationAsync(Target.Read(HttpContext), interestId, request, cancellationToken).ToOkAsync();

    [HttpPost("{interestId:guid}/respond-information")]
    public Task<IResult> RespondInformationAsync(Guid interestId, InterestActionRequest request, CancellationToken cancellationToken) =>
        nterestActionService.RespondInformationAsync(Target.Read(HttpContext), interestId, request, cancellationToken).ToOkAsync();

    [HttpPost("{interestId:guid}/remind")]
    public Task<IResult> RemindAsync(Guid interestId, CancellationToken cancellationToken) =>
        nterestActionService.RemindAsync(Target.Read(HttpContext), interestId, cancellationToken).ToOkAsync();

    [HttpGet("connections")]
    public Task<IResult> ListConnectionsAsync(CancellationToken cancellationToken) =>
        nterestConnectionService.ListAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("connections/{connectionId:guid}")]
    public Task<IResult> FindConnectionsAsync(Guid connectionId, CancellationToken cancellationToken) =>
        nterestConnectionService.FindAsync(Target.Read(HttpContext), connectionId, cancellationToken).ToOkAsync();

    [HttpPost("connections/{connectionId:guid}/close")]
    public Task<IResult> CloseAsync(Guid connectionId, InterestReasonRequest request, CancellationToken cancellationToken) =>
        nterestConnectionService.CloseAsync(Target.Read(HttpContext), connectionId, request, cancellationToken).ToOkAsync();
}
