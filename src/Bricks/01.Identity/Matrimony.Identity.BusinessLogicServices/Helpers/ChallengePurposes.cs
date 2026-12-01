using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class ChallengePurposes
{
    public static ChallengePurpose VerificationFor(ContactType type) =>
        type == ContactType.Email ? ChallengePurpose.EmailVerification : ChallengePurpose.PhoneVerification;
}
