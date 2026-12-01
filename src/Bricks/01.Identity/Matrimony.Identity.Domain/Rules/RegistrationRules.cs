using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Rules;

public static class RegistrationRules
{
    public static void EnsureTermsAccepted(bool isAccepted)
    {
        if (!isAccepted)
        {
            throw new BusinessRuleException("identity.terms_required", "Please accept the terms and privacy policy.");
        }
    }

    public static void EnsureNotVerified(bool isVerified)
    {
        if (isVerified)
        {
            throw new BusinessRuleException("identity.already_verified", "This contact is already verified. Sign in instead.");
        }
    }
}
