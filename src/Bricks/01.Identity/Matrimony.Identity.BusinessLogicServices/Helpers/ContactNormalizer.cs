using System.Net.Mail;
using Matrimony.Identity.BusinessLogicServices.Services;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class ContactNormalizer
{
    public static NormalizedContact Normalize(string? identifier)
    {
        var value = identifier?.Trim() ?? string.Empty;
        return value.Contains('@')
            ? new NormalizedContact(ContactType.Email, NormalizeEmail(value))
            : new NormalizedContact(ContactType.Phone, PhoneNumberNormalizer.Normalize(value));
    }

    public static NormalizedContact? TryNormalize(string? identifier)
    {
        try
        {
            return Normalize(identifier);
        }
        catch (BusinessRuleException)
        {
            return null;
        }
    }

    private static string NormalizeEmail(string value) =>
        MailAddress.TryCreate(value, out var address) && address.Address == value && value.Length <= 255
            ? value.ToLowerInvariant()
            : throw new BusinessRuleException("identity.invalid_email", "Enter a valid email address.");
}
