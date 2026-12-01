using Matrimony.Identity.BusinessLogicServices.Services;
using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class OtpChallengeFactory
{
    public static (OtpChallenge Challenge, string Code) Issue(string phoneNumber, DateTimeOffset now, TimeSpan lifetime)
    {
        var challengeId = Guid.CreateVersion7();
        var code = OtpCodeHasher.GenerateCode();
        return (OtpChallenge.Issue(challengeId, phoneNumber, OtpCodeHasher.Hash(challengeId, code), now.Add(lifetime)), code);
    }
}
