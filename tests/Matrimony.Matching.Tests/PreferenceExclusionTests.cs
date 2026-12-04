using Matrimony.Matching.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Tests;

public sealed class PreferenceExclusionTests
{
    [Fact]
    public void RejectsCandidateWithExcludedValue()
    {
        var preference = MatchTestData.BridePreference with { Exclusions = [new MatchPreferenceExclusion(PreferenceFieldCodes.Smoking, ["Regularly"])] };
        var candidate = MatchTestData.Party(MatchTestData.Groom with { Smoking = "Regularly" });
        Assert.False(MustHaveFilter.IsAcceptable(MatchTestData.Party(MatchTestData.Bride, preference), candidate));
    }

    [Fact]
    public void KeepsCandidateWhoseExcludedValueIsUndisclosed()
    {
        var preference = MatchTestData.BridePreference with { Exclusions = [new MatchPreferenceExclusion(PreferenceFieldCodes.Smoking, ["Regularly"])] };
        var candidate = MatchTestData.Party(MatchTestData.Groom with { Smoking = null });
        Assert.True(MustHaveFilter.IsAcceptable(MatchTestData.Party(MatchTestData.Bride, preference), candidate));
    }

    [Fact]
    public void KeepsCandidateWithUnknownValueWhenPolicyPasses()
    {
        var preference = MatchTestData.BridePreference with { PassWhenUnknown = [MustHaveCriteria.Age] };
        var candidate = MatchTestData.Party(MatchTestData.Groom with { Age = null });
        Assert.True(MustHaveFilter.IsAcceptable(MatchTestData.Party(MatchTestData.Bride, preference), candidate));
    }
}
