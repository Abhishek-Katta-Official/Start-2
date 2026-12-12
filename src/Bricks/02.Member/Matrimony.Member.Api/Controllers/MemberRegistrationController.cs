using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Member.Api.Controllers;

[ApiController]
[Route("api/members")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Member")]
public sealed class MemberRegistrationController(IMemberRegistrationService memberRegistrationService, IMemberUserService memberUserService) : ControllerBase
{
    [HttpPost]
    public Task<IResult> RegisterAsync(RegisterMemberRequest request, CancellationToken cancellationToken) =>
        memberRegistrationService.RegisterAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("registrations")]
    public Task<IResult> RegisterMembersRegistrationsAsync(RegisterMemberRequest request, CancellationToken cancellationToken) =>
        memberRegistrationService.RegisterAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("duplicates/check")]
    public Task<IResult> CheckDuplicatesAsync(DuplicateCheckRequest request, CancellationToken cancellationToken) =>
        memberRegistrationService.CheckDuplicatesAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("registrations/{registrationId:guid}")]
    public Task<IResult> FindRegistrationAsync(Guid registrationId, CancellationToken cancellationToken) =>
        memberRegistrationService.FindRegistrationAsync(User.ReadUserId(), registrationId, cancellationToken).ToOkAsync();

    [HttpGet("{memberId:guid}/registration")]
    public Task<IResult> FindMemberRegistrationAsync(Guid memberId, CancellationToken cancellationToken) =>
        memberRegistrationService.FindMemberRegistrationAsync(User.ReadUserId(), memberId, cancellationToken).ToOkOrNotFoundAsync();

    [HttpPost("invitations/accept")]
    public Task<IResult> AcceptInvitationAsync(AcceptInvitationRequest request, CancellationToken cancellationToken) =>
        memberUserService.AcceptInvitationAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
