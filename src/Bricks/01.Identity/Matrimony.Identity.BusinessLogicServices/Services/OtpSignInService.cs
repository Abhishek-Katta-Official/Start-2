using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.Integrations.Abstractions.Notifications;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class OtpSignInService(
    IOtpChallengeRepository challenges,
    OtpChallengeGuard guard,
    UserAccountRegistrar registrar,
    IAccessTokenIssuer tokenIssuer,
    IOtpDelivery otpDelivery,
    IOptions<OtpOptions> options,
    TimeProvider timeProvider) : IOtpSignInService
{
    public async Task<OtpChallengeResponse> RequestAsync(RequestOtpRequest request, CancellationToken cancellationToken)
    {
        var phoneNumber = PhoneNumberNormalizer.Normalize(request.PhoneNumber);
        var (challenge, code) = OtpChallengeFactory.Issue(phoneNumber, timeProvider.GetUtcNow(), options.Value.Lifetime);
        challenges.Add(challenge);
        await challenges.SaveChangesAsync(cancellationToken);
        await otpDelivery.SendAsync(phoneNumber, code, options.Value.Lifetime, cancellationToken);
        return challenge.MapToResponse(options.Value.ExposeCodeInResponse ? code : null);
    }

    public async Task<SessionResponse> VerifyAsync(VerifyOtpRequest request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var challenge = await guard.RequireUsableAsync(request.ChallengeId, now, cancellationToken);
        await guard.EnsureCodeMatchesAsync(challenge, request.Code, cancellationToken);
        challenge.Consume(now);
        var (user, isNewUser) = await registrar.SignInAsync(challenge.PhoneNumber, now, cancellationToken);
        return user.MapToSession(tokenIssuer.Issue(user), isNewUser);
    }
}
