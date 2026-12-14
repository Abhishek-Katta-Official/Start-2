using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Integrations.Notifications.Helpers;

public static class RecipientValidator
{
    private const int MinimumPhoneDigits = 6;

    private const int MaximumPhoneDigits = 15;

    public static bool IsDeliverable(NotificationChannelKind channel, string? recipient) => channel switch
    {
        _ when string.IsNullOrWhiteSpace(recipient) => false,
        NotificationChannelKind.Email => IsEmail(recipient!),
        NotificationChannelKind.Sms or NotificationChannelKind.WhatsApp => LooksLikePhone(recipient!),
        _ => true,
    };

    public static bool LooksLikePhone(string value)
    {
        var digitCount = value.Count(char.IsDigit);
        return digitCount is >= MinimumPhoneDigits and <= MaximumPhoneDigits && value.All(IsPhoneCharacter);
    }

    private static bool IsEmail(string value)
    {
        var separator = value.LastIndexOf('@');
        return separator > 0 && value.IndexOf('.', separator) > separator + 1 && !value.EndsWith('.');
    }

    private static bool IsPhoneCharacter(char character) => char.IsDigit(character) || character is '+' or '-' or ' ' or '(' or ')';
}
