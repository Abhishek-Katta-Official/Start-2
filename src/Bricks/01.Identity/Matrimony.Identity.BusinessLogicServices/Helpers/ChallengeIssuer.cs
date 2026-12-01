using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.BusinessLogicServices.Services;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.DTOs.Responses;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class ChallengeIssuer(IVerificationChallengeRepository challenges, IIdentityUnitOfWork unitOfWork, ChallengeDelivery delivery, IOptions<IdentityPolicyOptions> policy, IOptions<OtpOptions> otp, TimeProvider timeProvider)
{
    public async Task<ChallengeResponse> IssueAsync(Guid userId, Guid? contactId, ChallengePurpose purpose, NormalizedContact destination, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        await ChallengeThrottle.EnsureAllowedAsync(challenges, userId, purpose, now, policy.Value.MaximumChallengesPerHour, cancellationToken);
        var (challenge, code) = Create(userId, contactId, purpose, destination, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await delivery.SendAsync(destination, purpose, code, Lifetime(purpose), cancellationToken);
        return new ChallengeResponse(challenge.Id, challenge.Destination, challenge.ExpiresOn, otp.Value.ExposeCodeInResponse ? code : null);
    }

    private (VerificationChallenge Challenge, string Code) Create(Guid userId, Guid? contactId, ChallengePurpose purpose, NormalizedContact destination, DateTimeOffset now)
    {
        var (id, code) = (Guid.CreateVersion7(), OtpCodeHasher.GenerateCode());
        return (challenges.Add(VerificationChallenge.Issue(id, userId, contactId, purpose, DestinationMasker.Mask(destination), OtpCodeHasher.Hash(id, code), now.Add(Lifetime(purpose)))), code);
    }

    private TimeSpan Lifetime(ChallengePurpose purpose) =>
        TimeSpan.FromMinutes(purpose == ChallengePurpose.PasswordReset ? policy.Value.PasswordResetMinutes : policy.Value.VerificationCodeMinutes);
}
