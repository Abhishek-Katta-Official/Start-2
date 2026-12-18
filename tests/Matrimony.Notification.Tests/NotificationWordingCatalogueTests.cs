using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class NotificationWordingCatalogueTests
{
    [Fact]
    public void EveryCatalogueType_HasWording()
    {
        Assert.All(NotificationTypeCatalogue.All, definition => Assert.NotNull(NotificationWordingCatalogue.Require(definition.Code)));
    }

    [Fact]
    public void LockScreenText_HasNoPlaceholders()
    {
        Assert.All(NotificationWordingCatalogue.All, wording => Assert.Empty(PlaceholderParser.FindNames(wording.Title, wording.Body)));
    }

    [Fact]
    public void PersonalText_UsesOnlyTheTypeVariables()
    {
        Assert.All(NotificationWordingCatalogue.All, wording =>
            Assert.All(PlaceholderParser.FindNames(wording.PersonalBody), name => Assert.Contains(name, NotificationTypeCatalogue.Find(wording.Code)!.AllowedVariables)));
    }

    [Fact]
    public void Titles_StayWithinSixWords()
    {
        Assert.All(NotificationWordingCatalogue.All, wording => Assert.True(wording.Title.Split(' ').Length <= 6, wording.Code));
    }
}
