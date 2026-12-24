using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class DeliveryChannelRulesTests
{
    private static readonly HashSet<DeliveryChannel> Everything = [.. Enum.GetValues<DeliveryChannel>()];

    [Fact]
    public void Resolve_DropsAChannelTheMemberTurnedOff()
    {
        var preferences = PreferenceTestData.With(PreferenceTestData.Choice(NotificationCategory.Service, DeliveryChannel.Push, false));

        Assert.Equal([DeliveryChannel.InApp], Resolve("interest.received", preferences));
    }

    [Fact]
    public void Resolve_AddsAnOptedInChannelToTypesThatReachOut()
    {
        var preferences = PreferenceTestData.With(PreferenceTestData.Choice(NotificationCategory.Service, DeliveryChannel.Email, true));

        Assert.Equal([DeliveryChannel.InApp, DeliveryChannel.Email, DeliveryChannel.Push], Resolve("interest.received", preferences));
        Assert.Equal([DeliveryChannel.InApp], Resolve("interest.declined", preferences));
    }

    [Fact]
    public void Resolve_KeepsLockedSecurityChannelsAndNoOthers()
    {
        var preferences = PreferenceTestData.With(PreferenceTestData.Choice(NotificationCategory.Security, DeliveryChannel.Email, false));

        Assert.Equal([DeliveryChannel.InApp, DeliveryChannel.Email], Resolve("identity.password_changed", preferences));
    }

    [Fact]
    public void Resolve_IgnoresChannelsThePlatformDoesNotEnable()
    {
        Assert.Equal([DeliveryChannel.InApp], DeliveryChannelRules.Resolve(NotificationTypeCatalogue.Find("interest.received")!, new HashSet<DeliveryChannel> { DeliveryChannel.Email }, PreferenceTestData.With()));
    }

    private static IReadOnlyList<DeliveryChannel> Resolve(string typeCode, RecipientPreferences preferences) =>
        DeliveryChannelRules.Resolve(NotificationTypeCatalogue.Find(typeCode)!, Everything, preferences);
}
