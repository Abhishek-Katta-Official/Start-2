using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.Tests.Fakes;

namespace Matrimony.Search.Tests;

public sealed class ContactedExclusionTests
{
    private static readonly Guid Withheld = Guid.NewGuid();

    private static readonly Guid Contacted = Guid.NewGuid();

    [Theory]
    [InlineData(SearchActorKind.Member, true)]
    [InlineData(SearchActorKind.Delegate, true)]
    [InlineData(SearchActorKind.Matchmaker, false)]
    [InlineData(SearchActorKind.System, false)]
    public void DefaultsPerActorKind(SearchActorKind kind, bool expected) =>
        Assert.Equal(expected, ContactedExclusionRules.Resolve(SearchGenderRuleTests.Context(kind, "Male"), null));

    [Fact]
    public void HonoursAnExplicitChoice() =>
        Assert.Equal((false, true), (ContactedExclusionRules.Resolve(SearchGenderRuleTests.Context(SearchActorKind.Member, "Male"), false), ContactedExclusionRules.Resolve(SearchGenderRuleTests.Context(SearchActorKind.Matchmaker, "Male"), true)));

    [Fact]
    public void IgnoresTheOptionWithoutAMemberContext() =>
        Assert.False(ContactedExclusionRules.Resolve(SearchGenderRuleTests.Context(SearchActorKind.Staff, null), true));

    [Fact]
    public async Task AddsContactedProfilesToTheExcludedListOnlyWhenOn()
    {
        var context = SearchGenderRuleTests.Context(SearchActorKind.Member, "Male");
        var reader = new CandidateExclusionReader(new FakePrivacyPolicyDecider(Withheld), new FakeInterestHistoryReader(Contacted));
        var (on, off) = (await reader.ReadAsync(context, true, CancellationToken.None), await reader.ReadAsync(context, false, CancellationToken.None));
        Assert.Equal([context.RequireMember(), Withheld, Contacted, context.RequireMember(), Withheld], on.ExcludedUserIds.Concat(off.ExcludedUserIds));
    }

    [Fact]
    public async Task KeepsWithheldProfilesExcludedWhateverTheOption()
    {
        var reader = new CandidateExclusionReader(new FakePrivacyPolicyDecider(Withheld), new FakeInterestHistoryReader(Withheld));
        var exclusions = await reader.ReadAsync(SearchGenderRuleTests.Context(SearchActorKind.Member, "Male"), false, CancellationToken.None);
        Assert.Contains(Withheld, exclusions.ExcludedUserIds);
    }

    [Fact]
    public async Task ReadsNothingForStaffSearches()
    {
        var history = new FakeInterestHistoryReader(Contacted);
        var exclusions = await new CandidateExclusionReader(new FakePrivacyPolicyDecider(), history).ReadAsync(SearchGenderRuleTests.Context(SearchActorKind.Staff, null), true, CancellationToken.None);
        Assert.Equal((0, 0), (exclusions.ExcludedUserIds.Count, history.CallCount));
    }

    [Fact]
    public void MarksContactedProfilesOnlyWhenTheyAreShown()
    {
        var shown = new CandidateExclusions([], new Dictionary<Guid, string> { [Contacted] = "Sent" }, false);
        Assert.Equal(("Sent", null, null), (ContactedExclusionRules.FindStanding(Contacted, shown), ContactedExclusionRules.FindStanding(Guid.NewGuid(), shown), ContactedExclusionRules.FindStanding(Contacted, shown with { IsContactedExcluded = true })));
    }
}
