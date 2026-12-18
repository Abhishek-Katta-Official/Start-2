using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Enums;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class EnabledChannelReader(IOptions<NotificationOptions> options)
{
    public static readonly IReadOnlySet<DeliveryChannel> DefaultChannels = new HashSet<DeliveryChannel> { DeliveryChannel.InApp, DeliveryChannel.Email, DeliveryChannel.Sms };

    public IReadOnlySet<DeliveryChannel> Read() =>
        options.Value.Channels.Enabled.Length == 0
            ? DefaultChannels
            : options.Value.Channels.Enabled.Select(Parse).OfType<DeliveryChannel>().ToHashSet();

    private static DeliveryChannel? Parse(string value) =>
        Enum.TryParse<DeliveryChannel>(value, ignoreCase: true, out var channel) ? channel : null;
}
