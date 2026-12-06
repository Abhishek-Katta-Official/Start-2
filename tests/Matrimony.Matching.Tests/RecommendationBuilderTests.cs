using Matrimony.Matching.BusinessLogicServices.Helpers;
using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Tests;

public sealed class RecommendationBuilderTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 6, 0, 0, TimeSpan.Zero);

    [Fact]
    public void RecommendsAcceptableCandidate()
    {
        var built = Build(MatchTestData.Groom, new MemberExclusions(new HashSet<Guid>(), []));
        Assert.Equal(MatchTestData.CandidateId, Assert.Single(built).CandidateUserId);
    }

    [Fact]
    public void NeverReRecommendsADismissedCandidate()
    {
        var built = Build(MatchTestData.Groom, new MemberExclusions(new HashSet<Guid> { MatchTestData.CandidateId }, []));
        Assert.Empty(built);
    }

    [Fact]
    public void NeverRecommendsAWithheldCandidateEvenAsAMatchmakerPick()
    {
        var pick = MatchOverride.Create(MatchTestData.MemberId, MatchTestData.CandidateId, MatchOverrideKind.Include, "Families know each other", Guid.NewGuid());
        var built = Build(MatchTestData.Groom, new MemberExclusions(new HashSet<Guid>(), [pick], new HashSet<Guid> { MatchTestData.CandidateId }));
        Assert.Empty(built);
    }

    [Fact]
    public void RecommendsNobodyToARestrictedMember()
    {
        var built = Build(MatchTestData.Groom, new MemberExclusions(new HashSet<Guid>(), [], new HashSet<Guid>(), IsMemberRestricted: true));
        Assert.Empty(built);
    }

    [Fact]
    public void MatchmakerPickAppearsWithNoteEvenWhenMustHavesFail()
    {
        var pick = MatchOverride.Create(MatchTestData.MemberId, MatchTestData.CandidateId, MatchOverrideKind.Include, "Families know each other", Guid.NewGuid());
        var built = Build(MatchTestData.Groom with { Age = 45 }, new MemberExclusions(new HashSet<Guid>(), [pick]));
        var recommendation = Assert.Single(built);
        Assert.Equal((RecommendationSource.Matchmaker, "Families know each other"), (recommendation.Source, recommendation.MatchmakerNote));
    }

    [Fact]
    public void MatchmakerExclusionRemovesTheCandidate()
    {
        var removal = MatchOverride.Create(MatchTestData.MemberId, MatchTestData.CandidateId, MatchOverrideKind.Exclude, "Already met", Guid.NewGuid());
        var built = Build(MatchTestData.Groom, new MemberExclusions(new HashSet<Guid>(), [removal]));
        Assert.Empty(built);
    }

    private static IReadOnlyList<MatchRecommendation> Build(MatchProfileSnapshot candidate, MemberExclusions exclusions)
    {
        var preferences = new Dictionary<Guid, MatchPreferenceSnapshot> { [MatchTestData.MemberId] = MatchTestData.BridePreference };
        var pool = new MatchPool([MatchTestData.Bride, candidate], preferences, MatchScoringSettings.CreateDefault());
        return RecommendationBuilder.Build(pool.FindParty(MatchTestData.MemberId)!, pool, exclusions, Now);
    }
}
