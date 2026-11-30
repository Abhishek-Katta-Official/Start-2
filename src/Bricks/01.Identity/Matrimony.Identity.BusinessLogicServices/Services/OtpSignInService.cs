using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class OtpSignInService(
    IOtpChallengeRepository challenges,
    IUserAccountRepository users,
    IAccessTokenIssuer tokenIssuer,
    IOptions<OtpOptions> options,
    TimeProvider timeProvider) : IOtpSignInService
{
    public async Task<OtpChallengeResponse> RequestAsync(RequestOtpRequest request, CancellationToken cancellationToken)
    {
        var phoneNumber = PhoneNumberNormalizer.Normalize(request.PhoneNumber);
        var challengeId = Guid.CreateVersion7();
        var code = OtpCodeHasher.GenerateCode();
        var expiresOn = timeProvider.GetUtcNow().AddMinutes(options.Value.LifetimeMinutes);

        challenges.Add(OtpChallenge.Issue(challengeId, phoneNumber, OtpCodeHasher.Hash(challengeId, code), expiresOn));
        await challenges.SaveChangesAsync(cancellationToken);

        return new OtpChallengeResponse(challengeId, phoneNumber, expiresOn, options.Value.ExposeCodeInResponse ? code : null);
    }

    public async Task<SessionResponse> VerifyAsync(VerifyOtpRequest request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var challenge = await challenges.FindAsync(request.ChallengeId, cancellationToken);

        if (challenge is null || !challenge.IsUsable(now))
        {
            throw new BusinessRuleException("identity.otp_expired", "This code has expired or was already used. Request a new code.");
        }

        if (!OtpCodeHasher.Matches(challenge.Id, request.Code?.Trim() ?? string.Empty, challenge.CodeHash))
        {
            challenge.RegisterFailedAttempt();
            await challenges.SaveChangesAsync(cancellationToken);
            throw new BusinessRuleException(
                "identity.otp_incorrect",
                challenge.RemainingAttempts > 0
                    ? $"Incorrect code. {challenge.RemainingAttempts} attempts left."
                    : "Too many incorrect attempts. Request a new code.");
        }

        challenge.Consume(now);

        var user = await users.FindByPhoneAsync(challenge.PhoneNumber, cancellationToken);
        var isNewUser = user is null;
        if (user is null)
        {
            user = UserAccount.Register(challenge.PhoneNumber);
            users.Add(user);
        }

        if (user.IsLocked)
        {
            await challenges.SaveChangesAsync(cancellationToken);
            throw new BusinessRuleException("identity.locked", "This account is locked. Contact support.");
        }

        user.RecordSignIn(now);
        await users.SaveChangesAsync(cancellationToken);

        var token = tokenIssuer.Issue(user);
        return new SessionResponse(token.Token, token.ExpiresOn, user.MapToCurrentUser(), isNewUser);
    }
}
