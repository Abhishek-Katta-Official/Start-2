using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Identity.Api.Controllers;

[ApiController]
[Route("api/identity/me")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Identity")]
public sealed class MyAccountController(IUserAccountService userAccountService, IAccountService accountService, ISessionService sessionService) : ControllerBase
{
    [HttpGet]
    public Task<IResult> FindCurrentAsync(CancellationToken cancellationToken) =>
        userAccountService.FindCurrentAsync(User.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync();

    [HttpPatch]
    public Task<IResult> UpdateAsync(UpdateMyAccountRequest request, CancellationToken cancellationToken) =>
        accountService.UpdateAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("permissions")]
    public Task<IResult> ReadPermissionsAsync(CancellationToken cancellationToken) =>
        accountService.ReadPermissionsAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("contacts")]
    public Task<IResult> ListContactsAsync(CancellationToken cancellationToken) =>
        accountService.ListContactsAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("contacts")]
    public Task<IResult> AddContactAsync(AddContactRequest request, CancellationToken cancellationToken) =>
        accountService.AddContactAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("contacts/verify")]
    public Task<IResult> VerifyContactAsync(VerifyChallengeRequest request, CancellationToken cancellationToken) =>
        accountService.VerifyContactAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPut("contacts/{contactId:guid}/primary")]
    public Task<IResult> MakePrimaryAsync(Guid contactId, CancellationToken cancellationToken) =>
        accountService.MakePrimaryAsync(User.ReadUserId(), contactId, cancellationToken).ToOkAsync();

    [HttpDelete("contacts/{contactId:guid}")]
    public Task<IResult> RemoveContactAsync(Guid contactId, CancellationToken cancellationToken) =>
        accountService.RemoveContactAsync(User.ReadUserId(), contactId, cancellationToken).ToOkAsync();

    [HttpGet("sessions")]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        sessionService.ListAsync(User.ReadUserId(), User.ReadSessionId(), cancellationToken).ToOkAsync();

    [HttpDelete("sessions/{sessionId:guid}")]
    public Task<IResult> RevokeAsync(Guid sessionId, CancellationToken cancellationToken) =>
        sessionService.RevokeAsync(User.ReadUserId(), sessionId, User.ReadSessionId(), cancellationToken).ToOkAsync();
}
