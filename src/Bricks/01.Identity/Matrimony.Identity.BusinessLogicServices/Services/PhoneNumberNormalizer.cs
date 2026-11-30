using System.Text.RegularExpressions;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public static partial class PhoneNumberNormalizer
{
    public static string Normalize(string? phoneNumber)
    {
        var digits = DigitPattern().Replace(phoneNumber ?? string.Empty, string.Empty);

        if (digits.Length == 12 && digits.StartsWith("91", StringComparison.Ordinal))
        {
            digits = digits[2..];
        }

        if (digits.Length != 10 || !IndianMobilePattern().IsMatch(digits))
        {
            throw new BusinessRuleException("identity.invalid_phone", "Enter a valid 10-digit Indian mobile number.");
        }

        return $"+91{digits}";
    }

    [GeneratedRegex("[^0-9]")]
    private static partial Regex DigitPattern();

    [GeneratedRegex("^[6-9][0-9]{9}$")]
    private static partial Regex IndianMobilePattern();
}
