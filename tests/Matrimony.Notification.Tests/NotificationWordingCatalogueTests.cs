using Matrimony.Notification.Domain.Enums;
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
    public void GroupedWording_CoversEveryGroupedTypeAndUsesOnlyTheCount()
    {
        Assert.Equal(
            NotificationTypeCatalogue.All.Where(definition => definition.GroupPolicy == NotificationGroupPolicy.MergeUnread).Select(definition => definition.GroupedTemplateCode).Order(),
            NotificationWordingCatalogue.Grouped.Select(wording => wording.Code).Order());
        Assert.All(NotificationWordingCatalogue.Grouped, wording => Assert.Equal([ContentRequest.GroupCountVariable], PlaceholderParser.FindNames(wording.Title, wording.Body)));
    }

    [Fact]
    public void Titles_StayWithinSixWords()
    {
        Assert.All(NotificationWordingCatalogue.All, wording => Assert.True(wording.Title.Split(' ').Length <= 6, wording.Code));
    }
}
