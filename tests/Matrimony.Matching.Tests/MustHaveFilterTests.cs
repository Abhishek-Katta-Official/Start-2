using Matrimony.Matching.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Tests;

public sealed class MustHaveFilterTests
{
    [Fact]
    public void RejectsCandidateOutsideMustHaveAgeRange()
    {
        var member = MatchTestData.Party(MatchTestData.Bride, MatchTestData.BridePreference);
        var candidate = MatchTestData.Party(MatchTestData.Groom with { Age = 40 });
        Assert.False(MustHaveFilter.IsAcceptable(member, candidate));
    }

    [Fact]
    public void RejectsCandidateWhoseOwnMustHavesExcludeTheMember()
    {
        var member = MatchTestData.Party(MatchTestData.Bride, MatchTestData.BridePreference);
        var groomPreference = MatchPreferenceSnapshot.Open(MatchTestData.CandidateId) with { Cities = ["Bengaluru"], MustHaves = [MustHaveCriteria.City] };
        Assert.False(MustHaveFilter.IsAcceptable(member, MatchTestData.Party(MatchTestData.Groom, groomPreference)));
    }

    [Fact]
    public void AcceptsCandidateWhoMissesOnlyNiceToHaveCriteria()
    {
        var member = MatchTestData.Party(MatchTestData.Bride, MatchTestData.BridePreference);
        var candidate = MatchTestData.Party(MatchTestData.Groom with { Religion = "Christian", HighestEducation = "B.Com" });
        Assert.True(MustHaveFilter.IsAcceptable(member, candidate));
    }

    [Fact]
    public void RejectsCandidateOfTheSameGender()
    {
        var member = MatchTestData.Party(MatchTestData.Bride);
        var candidate = MatchTestData.Party(MatchTestData.Bride with { UserId = MatchTestData.CandidateId });
        Assert.False(MustHaveFilter.IsAcceptable(member, candidate));
    }

    [Fact]
    public void RejectsCandidateWithUnknownValueForMustHave()
    {
        var member = MatchTestData.Party(MatchTestData.Bride, MatchTestData.BridePreference);
        var candidate = MatchTestData.Party(MatchTestData.Groom with { Age = null });
        Assert.False(MustHaveFilter.IsAcceptable(member, candidate));
    }
}
