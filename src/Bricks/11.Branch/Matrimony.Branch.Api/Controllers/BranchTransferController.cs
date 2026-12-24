using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Endpoints.Authorization;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Branch.Api.Controllers;

[ApiController]
[Route("api/branches/transfers")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Branch moves")]
public sealed class BranchTransferController(IBranchTransferService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(BranchPermissions.View)]
    [EndpointSummary("Lists moves from or to the branches in the caller's scope.")]
    public Task<IReadOnlyList<BranchTransferResponse>> ListAsync(CancellationToken cancellationToken, bool openOnly = false) =>
        service.ListAsync(User.ReadUserId(), openOnly, cancellationToken);

    [HttpPost]
    [RequirePermission(BranchPermissions.RequestTransfer)]
    [EndpointSummary("Asks to move a member to another branch of the same bureau.")]
    public Task<BranchTransferResponse> RequestAsync(RequestTransferRequest request, CancellationToken cancellationToken) =>
        service.RequestAsync(User.ReadUserId(), request, cancellationToken);

    [HttpPost("{transferId:guid}/accept")]
    [RequirePermission(BranchPermissions.ApproveTransfer)]
    [EndpointSummary("Accepts a move for the receiving branch and moves the member.")]
    public Task<BranchTransferResponse> AcceptAsync(Guid transferId, AnswerTransferRequest request, CancellationToken cancellationToken) =>
        service.AcceptAsync(User.ReadUserId(), transferId, request, cancellationToken);

    [HttpPost("{transferId:guid}/decline")]
    [RequirePermission(BranchPermissions.ApproveTransfer)]
    [EndpointSummary("Declines a move for the receiving branch, with a reason.")]
    public Task<BranchTransferResponse> DeclineAsync(Guid transferId, AnswerTransferRequest request, CancellationToken cancellationToken) =>
        service.DeclineAsync(User.ReadUserId(), transferId, request, cancellationToken);

    [HttpPost("{transferId:guid}/cancel")]
    [RequirePermission(BranchPermissions.RequestTransfer)]
    [EndpointSummary("Takes back a move the caller's branch asked for.")]
    public Task<BranchTransferResponse> CancelAsync(Guid transferId, CancellationToken cancellationToken) =>
        service.CancelAsync(User.ReadUserId(), transferId, cancellationToken);
}
