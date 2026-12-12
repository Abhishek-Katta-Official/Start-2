using Matrimony.Endpoints;
using Matrimony.Identity.Api.Http;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Identity.Api.Controllers;

[ApiController]
[Route("api/identity")]
[Tags("Identity")]
public sealed class RecoveryController(IPasswordAuthenticationService passwordAuthenticationService, ISessionService sessionService) : ControllerBase
{
    [HttpPost("password/forgot")]
    [AllowAnonymous]
    public Task<IResult> ForgotAsync(ForgotPasswordRequest request, CancellationToken cancellationToken) =>
        passwordAuthenticationService.ForgotAsync(request, cancellationToken).ToOkAsync();

    [HttpPost("password/reset")]
    [AllowAnonymous]
    public Task<IResult> ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken) =>
        passwordAuthenticationService.ResetAsync(request, cancellationToken).ToOkAsync();

    [HttpPost("password/change")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ChangeAsync(ChangePasswordRequest request, CancellationToken cancellationToken) =>
        passwordAuthenticationService.ChangeAsync(User.ReadUserId(), User.ReadSessionId(), request, cancellationToken).ToOkAsync();

    [HttpPost("logout")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> SignOutAsync(CancellationToken cancellationToken) =>
        sessionService.SignOutAsync(User.ReadUserId(), User.ReadSessionId(), cancellationToken).ToSignedOutResultAsync(HttpContext);

    [HttpPost("logout-all")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> SignOutEverywhereAsync(CancellationToken cancellationToken) =>
        sessionService.SignOutEverywhereAsync(User.ReadUserId(), cancellationToken).ToSignedOutResultAsync(HttpContext);
}
