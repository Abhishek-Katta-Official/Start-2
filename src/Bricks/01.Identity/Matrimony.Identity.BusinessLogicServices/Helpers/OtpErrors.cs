using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class OtpErrors
{
    public static BusinessRuleException Incorrect(int remainingAttempts) =>
        new("identity.otp_incorrect", remainingAttempts > 0
            ? $"Incorrect code. {remainingAttempts} attempts left."
            : "Too many incorrect attempts. Request a new code.");
}
