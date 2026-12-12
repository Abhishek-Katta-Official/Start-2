using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.Tests;

public sealed class ActivityBandTests
{
    private static readonly SearchFilter WithinAWeek = new(SearchFieldCodes.ActivityLastActive, SearchOperator.Equals, ["7"]);

    public static Domain.Entities.CandidateSearchDocument Active(int daysAgo, ActivityAudience? audience)
    {
        var document = SearchTestData.Document(SearchTestData.Facts());
        document.ApplyActivity(SearchTestData.Now.AddDays(-daysAgo), audience);
        return document;
    }

    private static bool Matches(Domain.Entities.CandidateSearchDocument document, bool isAudienceRestricted) =>
        CandidatePredicates.Build(SearchFieldCatalogue.Find(SearchFieldCodes.ActivityLastActive)!, WithinAWeek, SearchTestData.Today, isAudienceRestricted).Compile()(document);

    [Theory]
    [InlineData(0, ActivityBand.ActiveThisWeek)]
    [InlineData(7, ActivityBand.ActiveThisWeek)]
    [InlineData(8, ActivityBand.ActiveThisMonth)]
    [InlineData(30, ActivityBand.ActiveThisMonth)]
    public void BandsRecentActivity(int daysAgo, ActivityBand expected) =>
        Assert.Equal(expected, ActivityBandRules.Band(SearchTestData.Now.AddDays(-daysAgo), SearchTestData.Today));

    [Fact]
    public void GivesNoBandForOldOrUnknownActivity() =>
        Assert.Equal((null, null), (ActivityBandRules.Band(SearchTestData.Now.AddDays(-31), SearchTestData.Today), ActivityBandRules.Band(null, SearchTestData.Today)));

    [Theory]
    [InlineData(ActivityAudience.Everyone, true)]
    [InlineData(ActivityAudience.Members, true)]
    [InlineData(ActivityAudience.Connections, false)]
    [InlineData(ActivityAudience.Nobody, false)]
    [InlineData(null, false)]
    public void MatchesOnlySharedActivityForMembers(ActivityAudience? audience, bool expected) =>
        Assert.Equal(expected, Matches(Active(3, audience), true));

    [Theory]
    [InlineData(ActivityAudience.Nobody)]
    [InlineData(null)]
    public void IgnoresTheAudienceForStaff(ActivityAudience? audience) => Assert.True(Matches(Active(3, audience), false));

    [Fact]
    public void LeavesOutCandidatesActiveBeforeTheWindow() => Assert.False(Matches(Active(9, ActivityAudience.Everyone), true));

    [Fact]
    public void NeverIncludesUnknownActivity() =>
        Assert.False(CandidatePredicates.Build(SearchFieldCatalogue.Find(SearchFieldCodes.ActivityLastActive)!, WithinAWeek with { IncludeUnknown = true }, SearchTestData.Today, false).Compile()(SearchTestData.Document(SearchTestData.Facts())));

    [Theory]
    [InlineData(true, ActivityAudience.Members, ActivityBandVisibility.Shown)]
    [InlineData(true, ActivityAudience.Connections, ActivityBandVisibility.NeedsConnection)]
    [InlineData(true, ActivityAudience.Nobody, ActivityBandVisibility.Hidden)]
    [InlineData(false, ActivityAudience.Nobody, ActivityBandVisibility.Shown)]
    public void DecidesWhoSeesTheBand(bool isMemberContext, ActivityAudience audience, ActivityBandVisibility expected) =>
        Assert.Equal(expected, ActivityBandRules.Visibility(isMemberContext, audience));

    [Fact]
    public void RefusesDayCountsOutsideTheOptions()
    {
        var issues = SearchFilterValidation.ListIssues([WithinAWeek with { Values = ["14"] }], SearchTestData.PlatformFields);
        Assert.Equal(SearchErrors.InvalidValue, issues.Single().Code);
    }

    [Fact]
    public void ReportsWhetherActivityChanged()
    {
        var document = Active(3, ActivityAudience.Members);
        Assert.Equal((false, true), (document.ApplyActivity(document.LastActiveOn, ActivityAudience.Members), document.ApplyActivity(document.LastActiveOn, ActivityAudience.Nobody)));
    }

    [Theory]
    [InlineData(true, ActivityAudience.Members, false, true)]
    [InlineData(true, ActivityAudience.Connections, true, true)]
    [InlineData(true, ActivityAudience.Connections, false, false)]
    [InlineData(true, ActivityAudience.Nobody, true, false)]
    [InlineData(false, ActivityAudience.Nobody, false, true)]
    public void ShowsTheBandOnlyToTheAllowedAudience(bool isMemberContext, ActivityAudience audience, bool isConnected, bool expected) =>
        Assert.Equal(expected, ActivityBandRules.IsShown(isMemberContext, audience, isConnected));
}
