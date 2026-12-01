using Matrimony.Identity.BusinessLogicServices.Services;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class OtpChallengeGuard(IOtpChallengeRepository challenges)
{
    public async Task<OtpChallenge> RequireUsableAsync(Guid challengeId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var challenge = await challenges.FindAsync(challengeId, cancellationToken);
        return challenge is not null && challenge.IsUsable(now)
            ? challenge
            : throw new BusinessRuleException("identity.otp_expired", "This code has expired or was already used. Request a new code.");
    }

    public async Task EnsureCodeMatchesAsync(OtpChallenge challenge, string? code, CancellationToken cancellationToken)
    {
        if (OtpCodeHasher.Matches(challenge.Id, code?.Trim() ?? string.Empty, challenge.CodeHash))
        {
            return;
        }

        challenge.RegisterFailedAttempt();
        await challenges.SaveChangesAsync(cancellationToken);
        throw OtpErrors.Incorrect(challenge.RemainingAttempts);
    }
}
