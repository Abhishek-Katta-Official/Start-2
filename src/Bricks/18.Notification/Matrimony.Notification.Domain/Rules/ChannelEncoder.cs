using System.Net;
using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class ChannelEncoder
{
    public const int SmsBodyLimit = 160;

    public const int PushBodyLimit = 120;

    public static string Encode(DeliveryChannel channel, string value) =>
        channel == DeliveryChannel.Email ? WebUtility.HtmlEncode(EncodePlain(value)) : EncodePlain(value);

    public static string EncodePlain(string value) => new(value.Where(character => !char.IsControl(character)).ToArray());

    public static string FinishBody(DeliveryChannel channel, string body) =>
        channel switch
        {
            DeliveryChannel.Email => HtmlBodySanitizer.Sanitize(body),
            DeliveryChannel.Sms => body.LimitTo(SmsBodyLimit),
            DeliveryChannel.Push => body.LimitTo(PushBodyLimit),
            _ => body,
        };
}
