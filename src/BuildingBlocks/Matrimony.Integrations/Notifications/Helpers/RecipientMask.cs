namespace Matrimony.Integrations.Notifications.Helpers;

public static class RecipientMask
{
    private const int VisiblePhoneDigits = 4;

    private const string Hidden = "***";

    public static string Mask(string? recipient) => recipient?.Trim() switch
    {
        null or "" => Hidden,
        var value when Guid.TryParse(value, out _) => value,
        var value when value.Contains('@') => MaskEmail(value),
        var value when RecipientValidator.LooksLikePhone(value) => MaskPhone(value),
        _ => Hidden,
    };

    private static string MaskPhone(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        return digits.Length <= VisiblePhoneDigits
            ? new string('*', digits.Length)
            : new string('*', digits.Length - VisiblePhoneDigits) + digits[^VisiblePhoneDigits..];
    }

    private static string MaskEmail(string email)
    {
        var separator = email.LastIndexOf('@');
        return $"{MaskFirstLetter(email[..separator])}@{MaskDomain(email[(separator + 1)..])}";
    }

    private static string MaskDomain(string domain)
    {
        var lastDot = domain.LastIndexOf('.');
        return lastDot <= 0 ? MaskFirstLetter(domain) : MaskFirstLetter(domain[..lastDot]) + domain[lastDot..];
    }

    private static string MaskFirstLetter(string part) => part.Length == 0 ? Hidden : $"{part[0]}{Hidden}";
}
