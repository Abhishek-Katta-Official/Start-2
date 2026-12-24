using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Admin.Api.Controllers;

[ApiController]
[Route("api/admin/history")]
[Tags("Admin")]
public sealed class FieldChangeHistoryController(IFieldChangeHistoryService service) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> ListAsync([FromQuery] FieldChangeHistoryRequest request, CancellationToken cancellationToken) =>
        service.ListForStaffAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/revert")]
    [RequirePermission("MEMBER.HISTORY.REVERT")]
    public Task<IResult> RevertAsync(Guid id, CancellationToken cancellationToken) =>
        service.RevertAsync(id, User.ReadUserId(), cancellationToken).ToOkAsync();
}
