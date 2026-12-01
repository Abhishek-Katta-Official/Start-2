using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class ChallengeThrottle
{
    public static async Task EnsureAllowedAsync(IVerificationChallengeRepository challenges, Guid userId, ChallengePurpose purpose, DateTimeOffset now, int maximumPerHour, CancellationToken cancellationToken)
    {
        if (await challenges.CountIssuedSinceAsync(userId, now.AddHours(-1), cancellationToken) >= maximumPerHour)
        {
            throw new BusinessRuleException("identity.too_many_codes", "Too many codes were requested. Wait an hour and try again.");
        }

        foreach (var open in await challenges.ListOpenAsync(userId, purpose, cancellationToken))
        {
            open.Supersede(now);
        }
    }
}
