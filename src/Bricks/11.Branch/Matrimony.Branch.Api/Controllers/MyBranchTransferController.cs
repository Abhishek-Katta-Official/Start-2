using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Branch.Api.Controllers;

[ApiController]
[Route("api/branches/transfers/mine")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Branch moves")]
public sealed class MyBranchTransferController(IMemberTransferService service) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lists the moves staff asked for the signed-in member, or for a member whose messages the caller handles.")]
    public Task<IReadOnlyList<MemberTransferResponse>> ListAsync(Guid? memberUserId, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), memberUserId ?? User.ReadUserId(), cancellationToken);

    [HttpPost("{transferId:guid}/refuse")]
    [EndpointSummary("Lets the member stay at their branch.")]
    public Task<IReadOnlyList<MemberTransferResponse>> RefuseAsync(Guid transferId, Guid? memberUserId, CancellationToken cancellationToken) =>
        service.RefuseAsync(User.ReadUserId(), memberUserId ?? User.ReadUserId(), transferId, cancellationToken);
}
