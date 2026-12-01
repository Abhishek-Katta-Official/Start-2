using Matrimony.Identity.BusinessLogicServices.Services;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class ChallengeVerifier(IVerificationChallengeRepository challenges, IIdentityUnitOfWork unitOfWork, TimeProvider timeProvider)
{
    public async Task<VerificationChallenge> VerifyAsync(Guid challengeId, string? code, IReadOnlyCollection<ChallengePurpose> purposes, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var challenge = await RequireUsableAsync(challengeId, purposes, now, cancellationToken);
        await EnsureCodeMatchesAsync(challenge, code, cancellationToken);
        challenge.Use(now);
        return challenge;
    }

    private async Task<VerificationChallenge> RequireUsableAsync(Guid challengeId, IReadOnlyCollection<ChallengePurpose> purposes, DateTimeOffset now, CancellationToken cancellationToken) =>
        await challenges.FindAsync(challengeId, cancellationToken) is { } challenge && purposes.Contains(challenge.Purpose) && challenge.IsUsable(now)
            ? challenge
            : throw IdentityErrors.ChallengeInvalid();

    private async Task EnsureCodeMatchesAsync(VerificationChallenge challenge, string? code, CancellationToken cancellationToken)
    {
        if (OtpCodeHasher.Matches(challenge.Id, code?.Trim() ?? string.Empty, challenge.CodeHash)) return;
        challenge.RegisterFailedAttempt();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        throw IdentityErrors.ChallengeInvalid();
    }
}
