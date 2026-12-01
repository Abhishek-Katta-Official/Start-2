using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Rules;
using Matrimony.Matching.Domain.Scoring;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public static class RecommendationBuilder
{
    public static IReadOnlyList<MatchRecommendation> Build(MatchParty member, MatchPool pool, MemberExclusions exclusions, DateTimeOffset now)
    {
        var candidates = pool.Profiles
            .Where(profile => profile.UserId != member.UserId && !exclusions.IsBlocked(profile.UserId))
            .Select(pool.PartyOf)
            .ToList();
        return [.. ListMatchmakerPicks(member, candidates, pool, exclusions, now), .. ListEnginePicks(member, candidates, pool, exclusions, now)];
    }

    private static IEnumerable<MatchRecommendation> ListMatchmakerPicks(MatchParty member, IReadOnlyList<MatchParty> candidates, MatchPool pool, MemberExclusions exclusions, DateTimeOffset now) =>
        candidates
            .Where(candidate => exclusions.FindPick(candidate.UserId) is not null && MustHaveFilter.AreOppositeGenders(member.Profile, candidate.Profile))
            .Select(candidate => MatchRecommendation.Create(member, candidate, pool.Evaluate(member, candidate), exclusions.FindPick(candidate.UserId), now));

    private static IEnumerable<MatchRecommendation> ListEnginePicks(MatchParty member, IReadOnlyList<MatchParty> candidates, MatchPool pool, MemberExclusions exclusions, DateTimeOffset now) =>
        candidates
            .Where(candidate => exclusions.FindPick(candidate.UserId) is null && MustHaveFilter.IsAcceptable(member, candidate))
            .Select(candidate => (Candidate: candidate, Evaluation: pool.Evaluate(member, candidate)))
            .OrderByDescending(scored => scored.Evaluation.Score)
            .ThenBy(scored => scored.Candidate.UserId)
            .Take(pool.Settings.DailyRecommendationLimit)
            .Select(scored => MatchRecommendation.Create(member, scored.Candidate, scored.Evaluation, null, now));
}
