using Matrimony.Endpoints;
using Matrimony.Identity.Api.Http;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Identity.Api.Controllers;

[ApiController]
[Route("api/identity")]
[Tags("Identity")]
public sealed class SignInController(IOtpSignInService otpSignInService, IPasswordAuthenticationService passwordAuthenticationService, ISessionService sessionService, IRegistrationService registrationService) : ControllerBase
{
    [HttpPost("otp/request")]
    [AllowAnonymous]
    public Task<IResult> RequestAsync(RequestOtpRequest request, CancellationToken cancellationToken) =>
        otpSignInService.RequestAsync(request, cancellationToken).ToOkAsync();

    [HttpPost("otp/verify")]
    [AllowAnonymous]
    public Task<IResult> VerifyAsync(VerifyOtpRequest request, CancellationToken cancellationToken) =>
        otpSignInService.VerifyAsync(request, HttpContext.ReadDevice(), cancellationToken).ToSessionResultAsync(HttpContext);

    [HttpPost("login")]
    [AllowAnonymous]
    public Task<IResult> SignInAsync(PasswordLoginRequest request, CancellationToken cancellationToken) =>
        passwordAuthenticationService.SignInAsync(request, HttpContext.ReadDevice(request.Device), cancellationToken).ToSessionResultAsync(HttpContext);

    [HttpPost("refresh")]
    [AllowAnonymous]
    public Task<IResult> RefreshAsync(RefreshSessionRequest? request, CancellationToken cancellationToken) =>
        sessionService.RefreshAsync(request?.RefreshToken ?? RefreshTokenCookie.Read(HttpContext), HttpContext.ReadDevice(), cancellationToken).ToSessionResultAsync(HttpContext);

    [HttpPost("register")]
    [AllowAnonymous]
    public Task<IResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken) =>
        registrationService.RegisterAsync(request, cancellationToken).ToOkAsync();

    [HttpPost("register/verify")]
    [AllowAnonymous]
    public Task<IResult> VerifyRegisterVerifyAsync(VerifyChallengeRequest request, CancellationToken cancellationToken) =>
        registrationService.VerifyAsync(request, HttpContext.ReadDevice(), cancellationToken).ToSessionResultAsync(HttpContext);

    [HttpPost("register/resend")]
    [AllowAnonymous]
    public Task<IResult> ResendAsync(ResendChallengeRequest request, CancellationToken cancellationToken) =>
        registrationService.ResendAsync(request, cancellationToken).ToOkAsync();
}
