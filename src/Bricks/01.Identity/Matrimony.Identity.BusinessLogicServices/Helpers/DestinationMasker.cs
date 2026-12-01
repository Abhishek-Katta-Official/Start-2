using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class DestinationMasker
{
    public static string Mask(NormalizedContact contact) => contact.Type == ContactType.Email ? MaskEmail(contact.Value) : MaskPhone(contact.Value);

    private static string MaskEmail(string email)
    {
        var at = email.IndexOf('@');
        return $"{email[..Math.Min(1, at)]}***{email[at..]}";
    }

    private static string MaskPhone(string phone) => $"{phone[..3]}******{phone[^4..]}";
}
