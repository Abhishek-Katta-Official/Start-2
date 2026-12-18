using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class NotificationDeepLinkRulesTests
{
    [Theory]
    [InlineData("/chat/{id}", "/chat/019b0000-0000-7000-8000-000000000001", true)]
    [InlineData("/chat/{id}", "/chat/", false)]
    [InlineData("/chat/{id}", "/chat/1/../../admin", false)]
    [InlineData("/interests", "/interests", true)]
    [InlineData("/interests", "/interests?tab=sent", false)]
    [InlineData("/interests", "javascript:alert(1)", false)]
    public void Matches_AcceptsOnlyThePatternShape(string pattern, string deepLink, bool expected)
    {
        Assert.Equal(expected, NotificationDeepLinkRules.Matches(pattern, deepLink));
    }

    [Fact]
    public void IsAllowed_WithoutDeepLink_IsAllowed()
    {
        Assert.True(NotificationDeepLinkRules.IsAllowed(NotificationTypeCatalogue.Find("interest.received")!, null));
    }
}
