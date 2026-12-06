using Matrimony.Identity.Api.Http;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class SignInEndpoints
{
    public static void MapSignInEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/otp/request", (RequestOtpRequest request, IOtpSignInService service, CancellationToken cancellationToken) =>
            service.RequestAsync(request, cancellationToken).ToOkAsync()).AllowAnonymous();
        group.MapPost("/otp/verify", (VerifyOtpRequest request, HttpContext http, IOtpSignInService service, CancellationToken cancellationToken) =>
            service.VerifyAsync(request, http.ReadDevice(), cancellationToken).ToSessionResultAsync(http)).AllowAnonymous();
        group.MapPost("/login", (PasswordLoginRequest request, HttpContext http, IPasswordAuthenticationService service, CancellationToken cancellationToken) =>
            service.SignInAsync(request, http.ReadDevice(request.Device), cancellationToken).ToSessionResultAsync(http)).AllowAnonymous();
        group.MapPost("/refresh", (RefreshSessionRequest? request, HttpContext http, ISessionService service, CancellationToken cancellationToken) =>
            service.RefreshAsync(request?.RefreshToken ?? RefreshTokenCookie.Read(http), http.ReadDevice(), cancellationToken).ToSessionResultAsync(http)).AllowAnonymous();
        group.MapRegistrationEndpoints();
    }

    private static void MapRegistrationEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/register", (RegisterRequest request, IRegistrationService service, CancellationToken cancellationToken) =>
            service.RegisterAsync(request, cancellationToken).ToOkAsync()).AllowAnonymous();
        group.MapPost("/register/verify", (VerifyChallengeRequest request, HttpContext http, IRegistrationService service, CancellationToken cancellationToken) =>
            service.VerifyAsync(request, http.ReadDevice(), cancellationToken).ToSessionResultAsync(http)).AllowAnonymous();
        group.MapPost("/register/resend", (ResendChallengeRequest request, IRegistrationService service, CancellationToken cancellationToken) =>
            service.ResendAsync(request, cancellationToken).ToOkAsync()).AllowAnonymous();
    }
}
