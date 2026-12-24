using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests;

public sealed class PreferenceRulesTests
{
    [Theory]
    [InlineData(NotificationCategory.Security, "InApp,Email,Sms,Push", "InApp,Email,Sms,Push")]
    [InlineData(NotificationCategory.Transactional, "InApp,Email,Push", "InApp")]
    [InlineData(NotificationCategory.Service, "InApp,Push", "")]
    [InlineData(NotificationCategory.Marketing, "", "")]
    public void Defaults_AndLocks_MatchTheCategory(NotificationCategory category, string onByDefault, string locked)
    {
        var channels = Enum.GetValues<DeliveryChannel>();

        Assert.Equal(onByDefault, string.Join(',', channels.Where(channel => PreferenceRules.IsOnByDefault(category, channel))));
        Assert.Equal(locked, string.Join(',', channels.Where(channel => PreferenceRules.IsLocked(category, channel))));
    }

    [Fact]
    public void LockedPreference_StaysOnWhateverTheChoice()
    {
        Assert.True(PreferenceRules.IsEnabled(NotificationCategory.Security, DeliveryChannel.Email, false));
        Assert.False(PreferenceRules.IsEnabled(NotificationCategory.Service, DeliveryChannel.Push, false));
    }

    [Fact]
    public void EnsureChangeable_RefusesTurningALockedChannelOff()
    {
        var exception = Assert.Throws<BusinessRuleException>(() => PreferenceRules.EnsureChangeable(NotificationCategory.Security, DeliveryChannel.Email, false));

        Assert.Equal(NotificationErrorCodes.PreferenceLocked, exception.Code);
    }

    [Theory]
    [InlineData(NotificationCategory.Marketing, DeliveryChannel.Email, "MARKETING_EMAIL")]
    [InlineData(NotificationCategory.Marketing, DeliveryChannel.Sms, "MARKETING_SMS")]
    [InlineData(NotificationCategory.Marketing, DeliveryChannel.WhatsApp, "MARKETING_WHATSAPP")]
    [InlineData(NotificationCategory.Marketing, DeliveryChannel.InApp, null)]
    [InlineData(NotificationCategory.Service, DeliveryChannel.Email, null)]
    public void ConsentRequirement_AppliesToMarketingOnContactChannels(NotificationCategory category, DeliveryChannel channel, string? expected)
    {
        Assert.Equal(expected, ConsentRequirement.FindPurpose(category, channel));
    }
}
