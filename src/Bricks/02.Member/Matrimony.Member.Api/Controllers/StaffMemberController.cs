using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Member.Api.Controllers;

[ApiController]
[Route("api/members/users/{userId:guid}")]
[RequirePermission("MEMBER.PROFILE.UPDATE")]
[Tags("Member")]
public sealed class StaffMemberController(IMemberAccountService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> FindForStaffAsync(Guid userId, CancellationToken cancellationToken) =>
        service.FindForStaffAsync(User.ReadUserId(), userId, cancellationToken).ToOkOrNotFoundAsync();

    [HttpPut]
    public Task<IResult> StartAsync(Guid userId, StartMemberRequest request, CancellationToken cancellationToken) =>
        service.StartAsync(User.ReadUserId(), userId, request, cancellationToken).ToOkAsync();

    [HttpPut("bureau")]
    public Task<IResult> AssignBureauAsync(Guid userId, AssignBureauRequest request, CancellationToken cancellationToken) =>
        service.AssignBureauAsync(User.ReadUserId(), userId, request, cancellationToken).ToOkAsync();

    [HttpPut("status")]
    public Task<IResult> ChangeStatusAsync(Guid userId, ChangeMemberStatusRequest request, CancellationToken cancellationToken) =>
        service.ChangeStatusAsync(User.ReadUserId(), userId, request, cancellationToken).ToOkAsync();
}
